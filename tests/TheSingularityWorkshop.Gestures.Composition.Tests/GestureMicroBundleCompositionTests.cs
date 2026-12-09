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
        var catalog = new InMemoryCatalog(bundle);
        var manifest = new RuntimeManifest(
            RuntimeId: 91001,
            Bundles: [new MicroBundleManifestEntry(bundle.Id, bundle.Descriptor.Version)]);

        var assembly = new FsmCos(catalog).Execute(manifest);

        var composed = Assert.Single(assembly.Bundles);
        Assert.Same(bundle, composed);
        Assert.Equal(0, assembly.ArbitrationRounds);

        var capability = Assert.IsType<GestureProcedureEvaluationMicroBundle>(composed);
        var pose = capability.Evaluate(CreateDefinition(), elapsedSeconds: 0.5, durationSeconds: 1.0);
        Assert.InRange(pose.NormalizedProgress, 0d, 1d);
        Assert.Single(pose.LocalTransforms);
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
