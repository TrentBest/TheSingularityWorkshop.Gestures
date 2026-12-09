using System.Numerics;
using TheSingularityWorkshop.Gestures;
using TheSingularityWorkshop.Gestures.MicroBundles;
using TheSingularityWorkshop.MicroBundleDomain;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureProcedureEvaluationMicroBundleTests
{
    [Fact]
    public void Bundle_implements_published_host_neutral_contract_without_domain_dependencies()
    {
        var bundle = new GestureProcedureEvaluationMicroBundle(314159, "0.1.0-alpha.1");

        Assert.IsAssignableFrom<IMicroBundle>(bundle);
        Assert.Equal(314159UL, bundle.Descriptor.Id);
        Assert.Equal("0.1.0-alpha.1", bundle.Descriptor.Version);
        Assert.Empty(bundle.Descriptor.Dependencies);
        Assert.Empty(bundle.Descriptor.Providers);
        Assert.Empty(bundle.Dependencies);
    }

    [Fact]
    public void Bundle_evaluation_matches_the_core_reference_evaluator()
    {
        var bundle = new GestureProcedureEvaluationMicroBundle(271828, "0.1.0-alpha.1");
        var definition = CreateDefinition();

        var expected = GestureEvaluator.Evaluate(
            definition,
            elapsedSeconds: 0.4,
            durationSeconds: 1.0,
            variation: new GestureVariation
            {
                MaximumSpeedDeviation = 0.2,
                MaximumLateralOffset = 0.15f
            },
            identitySeed: 42);

        var actual = bundle.Evaluate(
            definition,
            elapsedSeconds: 0.4,
            durationSeconds: 1.0,
            variation: new GestureVariation
            {
                MaximumSpeedDeviation = 0.2,
                MaximumLateralOffset = 0.15f
            },
            identitySeed: 42);

        Assert.Equal(expected.NormalizedProgress, actual.NormalizedProgress);
        Assert.Equal(expected.IsComplete, actual.IsComplete);
        Assert.Equal(expected.RootOffset, actual.RootOffset);
        Assert.Equal(expected.LocalTransforms.Count, actual.LocalTransforms.Count);
        foreach (var (name, transform) in expected.LocalTransforms)
            Assert.Equal(transform, actual.LocalTransforms[name]);
    }

    [Fact]
    public void Bundle_rejects_zero_runtime_identity_and_missing_version()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new GestureProcedureEvaluationMicroBundle(0, "0.1.0-alpha.1"));
        Assert.Throws<ArgumentException>(
            () => new GestureProcedureEvaluationMicroBundle(1, " "));
    }

    private static GestureDefinition CreateDefinition()
    {
        var start = new PoseTransform(Vector3.Zero, Quaternion.Identity, Vector3.One);
        var finish = new PoseTransform(new Vector3(1f, 2f, 3f), Quaternion.Identity, Vector3.One);
        return new GestureDefinition(
            "microbundle-test-procedure",
            [
                new GestureKeyframe(0d, new Dictionary<string, PoseTransform> { ["hand"] = start }),
                new GestureKeyframe(1d, new Dictionary<string, PoseTransform> { ["hand"] = finish })
            ]);
    }
}
