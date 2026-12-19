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
}
