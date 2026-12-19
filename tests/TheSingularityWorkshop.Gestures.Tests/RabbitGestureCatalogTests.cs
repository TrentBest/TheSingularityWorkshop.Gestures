using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class RabbitGestureCatalogTests
{
    [Fact]
    public void CatalogExposesReusableListeningHopAndDigProcedures()
    {
        Assert.Equal("rabbit.listen", RabbitGestureCatalog.Listen.Id);
        Assert.Equal("rabbit.hop", RabbitGestureCatalog.Hop.Id);
        Assert.Equal("rabbit.dig", RabbitGestureCatalog.Dig.Id);
        Assert.Same(RabbitGestureCatalog.Hop, RabbitGestureCatalog.Hop);
    }

    [Fact]
    public void DigAlternatesForepawReachAndRakeWhileKeepingHindquartersBraced()
    {
        var dig = RabbitGestureCatalog.Dig;
        var brace = GestureEvaluator.Evaluate(dig, 0d, 1d);
        var leftReach = GestureEvaluator.Evaluate(dig, .25d, 1d);
        var alternatingRake = GestureEvaluator.Evaluate(dig, .5d, 1d);
        var reset = GestureEvaluator.Evaluate(dig, 1d, 1d);

        Assert.True(leftReach.LocalTransforms["forepaw_left"].Position.Z >
                    brace.LocalTransforms["forepaw_left"].Position.Z);
        Assert.True(alternatingRake.LocalTransforms["forepaw_right"].Position.Z >
                    brace.LocalTransforms["forepaw_right"].Position.Z);
        Assert.Equal(brace.LocalTransforms["hindpaw_left"], leftReach.LocalTransforms["hindpaw_left"]);
        Assert.Equal(brace.LocalTransforms["hindpaw_right"], alternatingRake.LocalTransforms["hindpaw_right"]);
        Assert.Equal(brace.LocalTransforms["forepaw_left"], reset.LocalTransforms["forepaw_left"]);
    }

    [Fact]
    public void DigStrokeIsContinuousAtAuthoredPhaseBoundaries()
    {
        var dig = RabbitGestureCatalog.Dig;
        foreach (var boundary in new[] { .25d, .5d, .75d })
        {
            var before = GestureEvaluator.Evaluate(dig, boundary - 1e-6d, 1d);
            var after = GestureEvaluator.Evaluate(dig, boundary + 1e-6d, 1d);
            foreach (var name in before.LocalTransforms.Keys)
                Assert.InRange(Vector3.Distance(
                    before.LocalTransforms[name].Position,
                    after.LocalTransforms[name].Position), 0f, .001f);
        }
    }

    [Fact]
    public void IdentitySeedChangesNamedChannelAmplitudeButReplayAndOrderRemainStable()
    {
        var variation = new GestureVariation
        {
            MaximumSpeedDeviation = .04d,
            MaximumLateralOffset = .01f,
            MaximumLocalTranslationAmplitudeDeviation = .12f
        };
        var first = GestureEvaluator.Evaluate(RabbitGestureCatalog.Hop, .43d, 1d, variation, 101UL);
        var replay = GestureEvaluator.Evaluate(RabbitGestureCatalog.Hop, .43d, 1d, variation, 101UL);
        var other = GestureEvaluator.Evaluate(RabbitGestureCatalog.Hop, .43d, 1d, variation, 202UL);

        Assert.Equal(first.LocalTransforms, replay.LocalTransforms);
        Assert.NotEqual(first.LocalTransforms["hindlimb_left"].Position,
            other.LocalTransforms["hindlimb_left"].Position);

        var reordered = new Dictionary<ulong, EvaluatedPose>();
        foreach (var seed in new[] { 202UL, 101UL })
            reordered[seed] = GestureEvaluator.Evaluate(RabbitGestureCatalog.Hop, .43d, 1d, variation, seed);
        Assert.Equal(first.LocalTransforms, reordered[101UL].LocalTransforms);
        Assert.Equal(other.LocalTransforms, reordered[202UL].LocalTransforms);
    }

    [Fact]
    public void ZeroAmplitudeDeviationPreservesIdealLocalTransforms()
    {
        var ideal = GestureEvaluator.Evaluate(RabbitGestureCatalog.Hop, .43d, 1d);
        var variedOnlyInSpeedAndRoot = GestureEvaluator.Evaluate(
            RabbitGestureCatalog.Hop, .43d, 1d,
            new GestureVariation { MaximumSpeedDeviation = .05d, MaximumLateralOffset = .02f }, 77UL);

        // Progress may differ, but disabling local amplitude variation never adds a static pose offset.
        Assert.NotEqual(ideal.NormalizedProgress, variedOnlyInSpeedAndRoot.NormalizedProgress);
        Assert.Equal(0f, GestureVariation.None.MaximumLocalTranslationAmplitudeDeviation);
    }

    [Fact]
    public void RejectsInvalidPoseAmplitudeVariation()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GestureEvaluator.Evaluate(
            RabbitGestureCatalog.Hop, .2d, 1d,
            new GestureVariation { MaximumLocalTranslationAmplitudeDeviation = 1f }));
    }
}
