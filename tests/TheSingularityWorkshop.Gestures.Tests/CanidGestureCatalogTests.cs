using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class CanidGestureCatalogTests
{
    [Fact]
    public void FoxWalkUsesExplicitQuadrupedChannelsAndClosesItsStrideCycle()
    {
        var gesture = CanidGestureCatalog.FoxWalk;

        Assert.Equal("fox.walk.reference", gesture.Id);
        Assert.Equal(5, gesture.Keyframes.Count);
        var channels = gesture.Keyframes[0].LocalTransforms.Keys.ToHashSet(StringComparer.Ordinal);
        foreach (var channel in new[]
        {
            "root", "pelvis", "spine", "neck", "head",
            "forelimb_left", "forelimb_right", "forepaw_left", "forepaw_right",
            "hindlimb_left", "hindlimb_right", "hindpaw_left", "hindpaw_right",
            "tail_01", "tail_02"
        })
            Assert.Contains(channel, channels);

        var start = GestureEvaluator.Evaluate(gesture, 0d, 1d);
        var end = GestureEvaluator.Evaluate(gesture, 1d, 1d);
        Assert.Equal(start.LocalTransforms.Keys.Order(), end.LocalTransforms.Keys.Order());
        foreach (var channel in start.LocalTransforms.Keys)
        {
            var startPose = start.LocalTransforms[channel];
            var endPose = end.LocalTransforms[channel];
            Assert.InRange(Vector3.Distance(startPose.Position, endPose.Position), 0f, 1e-6f);
            Assert.InRange(Vector3.Distance(startPose.Scale, endPose.Scale), 0f, 1e-6f);
            // Quaternion interpolation/normalization can differ by a few float ULPs
            // at the closed endpoints even when the represented orientation is equal.
            var orientationAgreement = MathF.Abs(Quaternion.Dot(startPose.Rotation, endPose.Rotation));
            Assert.InRange(MathF.Abs(1f - orientationAgreement), 0f, 1e-6f);
        }
    }

    [Fact]
    public void FoxWalkIsDeterministicAndHasDistinctOpposedStridePhases()
    {
        var first = GestureEvaluator.Evaluate(CanidGestureCatalog.FoxWalk, .25d, 1d);
        var replay = GestureEvaluator.Evaluate(CanidGestureCatalog.FoxWalk, .25d, 1d);
        var opposite = GestureEvaluator.Evaluate(CanidGestureCatalog.FoxWalk, .75d, 1d);

        Assert.Equal(first.LocalTransforms, replay.LocalTransforms);
        Assert.NotEqual(first.LocalTransforms["forepaw_left"], opposite.LocalTransforms["forepaw_left"]);
        Assert.NotEqual(first.LocalTransforms["hindpaw_right"], opposite.LocalTransforms["hindpaw_right"]);
    }

    [Fact]
    public void DogRestIsAStablePoseAndDoesNotEncodeWakeOrLocomotion()
    {
        var gesture = CanidGestureCatalog.DogRest;
        Assert.Equal("dog.rest.reference", gesture.Id);
        var start = GestureEvaluator.Evaluate(gesture, 0d, 1d);
        var middle = GestureEvaluator.Evaluate(gesture, .5d, 1d);
        var end = GestureEvaluator.Evaluate(gesture, 1d, 1d);

        Assert.Equal(start.LocalTransforms, middle.LocalTransforms);
        Assert.Equal(start.LocalTransforms, end.LocalTransforms);
        Assert.Equal(0f, start.RootOffset.Length());
    }

    [Fact]
    public void FoxLeapUsesTheCanidChannelsAndExposesCrouchTuckReachAndRecovery()
    {
        var gesture = CanidGestureCatalog.FoxLeap;
        Assert.Equal("fox.leap.reference", gesture.Id);
        Assert.Equal(4, gesture.Keyframes.Count);

        var walkChannels = CanidGestureCatalog.FoxWalk.Keyframes[0].LocalTransforms.Keys
            .Order(StringComparer.Ordinal).ToArray();
        var leapChannels = gesture.Keyframes[0].LocalTransforms.Keys
            .Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(walkChannels, leapChannels);

        var crouch = GestureEvaluator.Evaluate(gesture, 0d, 1d);
        var tuck = GestureEvaluator.Evaluate(gesture, .25d, 1d);
        var reach = GestureEvaluator.Evaluate(gesture, .65d, 1d);
        var recovery = GestureEvaluator.Evaluate(gesture, 1d, 1d);
        var replay = GestureEvaluator.Evaluate(gesture, .25d, 1d);

        Assert.True(tuck.LocalTransforms["forepaw_left"].Position.Y >
                    crouch.LocalTransforms["forepaw_left"].Position.Y);
        Assert.True(tuck.LocalTransforms["hindpaw_left"].Position.Y >
                    crouch.LocalTransforms["hindpaw_left"].Position.Y);
        Assert.True(reach.LocalTransforms["forepaw_left"].Position.Z >
                    tuck.LocalTransforms["forepaw_left"].Position.Z);
        AssertTransformsEquivalent(tuck.LocalTransforms, replay.LocalTransforms);
        Assert.Equal(PoseTransform.Identity, crouch.LocalTransforms["root"]);
        Assert.Equal(PoseTransform.Identity, tuck.LocalTransforms["root"]);
        Assert.Equal(PoseTransform.Identity, reach.LocalTransforms["root"]);
        Assert.Equal(PoseTransform.Identity, recovery.LocalTransforms["root"]);
        AssertTransformsEquivalent(
            GestureEvaluator.Evaluate(CanidGestureCatalog.FoxWalk, 0d, 1d).LocalTransforms,
            recovery.LocalTransforms);
    }

    private static void AssertTransformsEquivalent(
        IReadOnlyDictionary<string, PoseTransform> expected,
        IReadOnlyDictionary<string, PoseTransform> actual)
    {
        Assert.Equal(expected.Keys.Order(StringComparer.Ordinal), actual.Keys.Order(StringComparer.Ordinal));
        foreach (var channel in expected.Keys)
        {
            var expectedPose = expected[channel];
            var actualPose = actual[channel];
            Assert.InRange(Vector3.Distance(expectedPose.Position, actualPose.Position), 0f, 1e-6f);
            Assert.InRange(Vector3.Distance(expectedPose.Scale, actualPose.Scale), 0f, 1e-6f);
            var orientationAgreement = MathF.Abs(Quaternion.Dot(expectedPose.Rotation, actualPose.Rotation));
            Assert.InRange(MathF.Abs(1f - orientationAgreement), 0f, 1e-6f);
        }
    }

}
