using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class MotionStudioMimeGestureCatalogTests
{
    [Fact]
    public void CatalogContainsFourCoreLessonsAndAnAbsurdDigitalRealityGag()
    {
        Assert.Equal(
            new[]
            {
                "mime.digital-elevator-glitch",
                "mime.elevator-ride",
                "mime.invisible-box",
                "mime.rope-balance",
                "mime.wall-resistance"
            },
            MotionStudioMimeGestureCatalog.All.Select(procedure => procedure.Gesture.Id));
    }

    [Fact]
    public void EveryProcedureHasOrderedPhasesAndResolvableProviderLocalAnchorChannels()
    {
        foreach (var procedure in MotionStudioMimeGestureCatalog.All)
        {
            Assert.NotEmpty(procedure.Phases);
            Assert.Equal(0d, procedure.Phases[0].StartProgression);
            Assert.Equal(1d, procedure.Phases[^1].EndProgression);

            for (var index = 0; index < procedure.Phases.Count; index++)
            {
                var phase = procedure.Phases[index];
                Assert.True(phase.StartProgression < phase.EndProgression);
                if (index > 0)
                    Assert.Equal(procedure.Phases[index - 1].EndProgression, phase.StartProgression);
            }

            Assert.NotEmpty(procedure.Gesture.Anchors);
            Assert.Equal(
                procedure.Gesture.Anchors.Count,
                procedure.Gesture.Anchors.Select(anchor => anchor.Name).Distinct(StringComparer.Ordinal).Count());

            foreach (var anchor in procedure.Gesture.Anchors)
            {
                Assert.Contains(anchor.ParentJoint, procedure.Gesture.Keyframes[0].LocalTransforms.Keys);
                Assert.Contains(anchor.ParentJoint, procedure.Gesture.Keyframes[^1].LocalTransforms.Keys);
            }
        }
    }

    [Fact]
    public void EveryProcedureProducesDeterministicPoseAndPointTraceEvidence()
    {
        foreach (var procedure in MotionStudioMimeGestureCatalog.All)
        {
            var first = GestureMotionTraceSampler.Sample(
                procedure.Gesture, durationSeconds: 1.25d, sampleCount: 41, identitySeed: 0xC0FFEEUL);
            var repeated = GestureMotionTraceSampler.Sample(
                procedure.Gesture, durationSeconds: 1.25d, sampleCount: 41, identitySeed: 0xC0FFEEUL);

            Assert.Equal(41, first.Poses.Count);
            Assert.Equal(first.Tracks.Select(track => track.TransformName),
                repeated.Tracks.Select(track => track.TransformName));

            for (var sampleIndex = 0; sampleIndex < first.Poses.Count; sampleIndex++)
            {
                var pose = first.Poses[sampleIndex];
                var repeatedPose = repeated.Poses[sampleIndex];
                Assert.Equal(pose.NormalizedProgress, repeatedPose.NormalizedProgress);
                Assert.Equal(pose.LocalTransforms.Keys.OrderBy(key => key, StringComparer.Ordinal),
                    repeatedPose.LocalTransforms.Keys.OrderBy(key => key, StringComparer.Ordinal));

                foreach (var (name, transform) in pose.LocalTransforms)
                    Assert.Equal(transform, repeatedPose.LocalTransforms[name]);
            }

            foreach (var track in first.Tracks)
            {
                Assert.Equal(41, track.Points.Count);
                for (var sampleIndex = 0; sampleIndex < track.Points.Count; sampleIndex++)
                {
                    var point = track.Points[sampleIndex];
                    Assert.Equal(first.Poses[sampleIndex].NormalizedProgress, point.GestureProgress, 12);
                    Assert.Equal(first.Poses[sampleIndex].TransformProgress[track.TransformName], point.TrackProgress, 12);
                    Assert.Equal(first.Poses[sampleIndex].LocalTransforms[track.TransformName], point.LocalTransform);
                }
            }
        }
    }

    [Fact]
    public void WallProcedureShowsPalmsFindingAndCompressingAgainstAPlane()
    {
        var approach = GestureEvaluator.Evaluate(MotionStudioMimeGestureCatalog.WallResistance.Gesture, .2d, 1d);
        var contact = GestureEvaluator.Evaluate(MotionStudioMimeGestureCatalog.WallResistance.Gesture, .4d, 1d);
        var compression = GestureEvaluator.Evaluate(MotionStudioMimeGestureCatalog.WallResistance.Gesture, .65d, 1d);

        Assert.True(contact.LocalTransforms["left_hand"].Position.Z >
                    approach.LocalTransforms["left_hand"].Position.Z);
        Assert.True(contact.LocalTransforms["right_hand"].Position.Z >
                    approach.LocalTransforms["right_hand"].Position.Z);
        Assert.True(compression.LocalTransforms["head"].Position.Y <
                    contact.LocalTransforms["head"].Position.Y);
        Assert.Contains(MotionStudioMimeGestureCatalog.WallResistance.Gesture.Anchors,
            anchor => anchor.Name == "wall.surface");
    }

    [Fact]
    public void ElevatorRideDefinesAPlatformAndBraceButDoesNotMoveItsOwnWorldRoot()
    {
        var ride = MotionStudioMimeGestureCatalog.ElevatorRide.Gesture;
        var brace = GestureEvaluator.Evaluate(ride, .4d, 1d);
        var floatAtStop = GestureEvaluator.Evaluate(ride, .7d, 1d);

        Assert.True(brace.LocalTransforms["pelvis"].Position.Y < floatAtStop.LocalTransforms["pelvis"].Position.Y);
        Assert.All(ride.Keyframes, frame =>
            Assert.Equal(System.Numerics.Vector3.Zero, frame.LocalTransforms["root"].Position));
        Assert.Contains(ride.Anchors, anchor => anchor.Name == "lift.platform");
    }

    [Fact]
    public void BoxProcedureFoldsThePerformerIntoTheAuthoredInterior()
    {
        var box = MotionStudioMimeGestureCatalog.InvisibleBox.Gesture;
        var beforeFold = GestureEvaluator.Evaluate(box, .48d, 1d);
        var inside = GestureEvaluator.Evaluate(box, .66d, 1d);

        Assert.True(inside.LocalTransforms["spine"].Position.Y < beforeFold.LocalTransforms["spine"].Position.Y);
        Assert.True(inside.LocalTransforms["head"].Position.Y < beforeFold.LocalTransforms["head"].Position.Y);
        Assert.Contains(box.Anchors, anchor => anchor.Name == "box.interior");
        Assert.Contains(box.Anchors, anchor => anchor.Name == "box.top");
    }

    [Fact]
    public void RopeProcedureUsesTwoHandGripsAndAProviderSuppliedSupportPath()
    {
        var rope = MotionStudioMimeGestureCatalog.RopeBalance.Gesture;
        var tension = GestureEvaluator.Evaluate(rope, .32d, 1d);
        var balance = GestureEvaluator.Evaluate(rope, .52d, 1d);

        Assert.True(MathF.Abs(balance.LocalTransforms["left_hand"].Position.X) >
                    MathF.Abs(tension.LocalTransforms["left_hand"].Position.X));
        Assert.Contains(rope.Anchors, anchor => anchor.Name == "rope.hand-grip-left");
        Assert.Contains(rope.Anchors, anchor => anchor.Name == "rope.hand-grip-right");
        Assert.Contains(rope.Anchors, anchor => anchor.Name == "rope.support-path");
    }

    [Fact]
    public void DigitalElevatorGagIsAnExplicitStationaryRootPresentationBeat()
    {
        var gag = MotionStudioMimeGestureCatalog.DigitalElevatorGlitch.Gesture;
        var theatricalRise = GestureEvaluator.Evaluate(gag, .4d, 1d);

        Assert.All(gag.Keyframes, frame =>
            Assert.Equal(System.Numerics.Vector3.Zero, frame.LocalTransforms["root"].Position));
        Assert.True(theatricalRise.LocalTransforms["left_hand"].Position.Y > 1.4f);
        Assert.True(theatricalRise.LocalTransforms["right_hand"].Position.Y > 1.4f);
        Assert.Contains(gag.Anchors, anchor => anchor.Name == "observer.up");
    }
}
