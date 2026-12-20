using System.Numerics;
using TheSingularityWorkshop.FSM_COS;
using TheSingularityWorkshop.Gestures;
using TheSingularityWorkshop.Gestures.MicroBundles;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Composition.Tests;

public sealed class GestureMicroBundleCompositionTests
{
    [Fact]
    public void FsmCos_composes_the_Gesture_capability_and_returns_the_evaluable_bundle()
    {
        var bundle = new GestureProcedureEvaluationMicroBundle(41001, "0.1.0-alpha.1");
        var spatialBundle = new SpatialAffordanceEvaluationMicroBundle(41002, "0.1.0-alpha.1");
        var catalog = new InMemoryCatalog(bundle, spatialBundle);
        var manifest = new RuntimeManifest(
            RuntimeId: 91001,
            Bundles:
            [
                new MicroBundleManifestEntry(bundle.Descriptor.Id, bundle.Descriptor.Version),
                new MicroBundleManifestEntry(spatialBundle.Descriptor.Id, spatialBundle.Descriptor.Version)
            ]);

        var assembly = new FsmCos(catalog).Execute(manifest);

        Assert.Equal(2, assembly.Bundles.Count);
        Assert.Equal(0, assembly.ArbitrationRounds);

        var capability = Assert.Single(assembly.Bundles.OfType<GestureProcedureEvaluationMicroBundle>());
        var composedSpatial = Assert.Single(assembly.Bundles.OfType<SpatialAffordanceEvaluationMicroBundle>());
        Assert.Same(bundle, capability);
        Assert.Same(spatialBundle, composedSpatial);

        var pose = capability.Evaluate(CreateDefinition(), elapsedSeconds: 0.5, durationSeconds: 1.0);
        Assert.InRange(pose.NormalizedProgress, 0d, 1d);
        Assert.Single(pose.LocalTransforms);

        var affordance = new SpatialAffordanceDefinition(
            "generic.target",
            "right-hand",
            "player",
            SpatialTargetRegion.Sphere(Vector3.Zero, 0.2f),
            toleranceMeters: 0.05f,
            minimumTrackingConfidence: 0.7d,
            availableFromNanoseconds: 10,
            expiresAtNanoseconds: 1000,
            maximumObservationAgeNanoseconds: 100);
        var observation = new GestureSpatialObservation(
            "right-hand", 100, "player", new Vector3(0.1f, 0f, 0f), 0.95d, GestureTrackingState.Tracked);
        Assert.Equal(
            SpatialAffordanceStatus.Accepted,
            composedSpatial.Evaluate(affordance, observation, evaluatedAtNanoseconds: 120).Status);
    }

    [Fact]
    public void FsmCos_fails_closed_when_the_catalog_cannot_resolve_the_exact_spatial_capability_version()
    {
        var spatialBundle = new SpatialAffordanceEvaluationMicroBundle(41002, "0.1.0-alpha.1");
        var manifest = new RuntimeManifest(
            RuntimeId: 91002,
            Bundles:
            [
                new MicroBundleManifestEntry(spatialBundle.Descriptor.Id, "0.1.0-alpha.2")
            ]);

        var exception = Assert.Throws<InvalidOperationException>(() =>
            new FsmCos(new InMemoryCatalog(spatialBundle)).Execute(manifest));

        Assert.Contains("could not be resolved", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static GestureDefinition CreateDefinition()
    {
        var start = PoseTransform.Identity;
        var finish = new PoseTransform(new Vector3(0.5f, 0.25f, 0f), Quaternion.Identity, Vector3.One);
        return new GestureDefinition(
            "fsm-cos-composition-proof",
            [
                new GestureKeyframe(0d, new Dictionary<string, PoseTransform> { ["hand"] = start }),
                new GestureKeyframe(1d, new Dictionary<string, PoseTransform> { ["hand"] = finish })
            ]);
    }

    private sealed class InMemoryCatalog : IMicroBundleCatalog
    {
        private readonly IReadOnlyDictionary<ulong, IMicroBundle> _bundles;

        public InMemoryCatalog(params IMicroBundle[] bundles) =>
            _bundles = bundles.ToDictionary(bundle => bundle.Id);

        public bool TryResolve(ulong bundleId, string version, out IMicroBundle? bundle)
        {
            if (_bundles.TryGetValue(bundleId, out var found) &&
                string.Equals(found.Descriptor.Version, version, StringComparison.Ordinal))
            {
                bundle = found;
                return true;
            }

            bundle = null;
            return false;
        }

        public bool TryResolve(ulong bundleId, out IMicroBundle? bundle) =>
            _bundles.TryGetValue(bundleId, out bundle);
    }
}
