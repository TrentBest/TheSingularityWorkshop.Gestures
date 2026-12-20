using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureRigPoseEvaluatorTests
{
    [Fact]
    public void EvaluatesNamedTracksAndResolvesThemThroughCallerDefinedRigTopology()
    {
        var gesture = CreateGesture();
        var bindings = new[]
        {
            new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
            new GestureRigPartBinding("hand-track", "left-hand", "pelvis", PoseTransform.Identity)
        };

        var result = GestureRigPoseEvaluator.Evaluate(
            gesture,
            "actor.rig.17",
            new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One),
            bindings,
            0.5d,
            1d);

        Assert.Equal("wave", result.GestureId);
        Assert.Equal(0.5d, result.GesturePose.NormalizedProgress, 6);
        Assert.Equal("actor.rig.17", result.RigPose.RigId);
        Assert.Equal("pelvis", result.RigPose.RootPartId);
        Assert.Equal(new Vector3(11f, 0f, 0f),
            Vector3.Transform(Vector3.Zero, result.RigPose.Nodes.Single(node => node.PartId == "pelvis").WorldTransform));
        Assert.Equal(new Vector3(11f, 2f, 0f),
            Vector3.Transform(Vector3.Zero, result.RigPose.Nodes.Single(node => node.PartId == "left-hand").WorldTransform));
    }

    [Fact]
    public void UsesRestTransformForBoundPartsWithoutAnAnimatedTrack()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5d, 1d);
        var rest = new PoseTransform(new Vector3(0f, 3f, 0f), Quaternion.Identity, Vector3.One);
        var result = GestureRigPoseEvaluator.Resolve(
            "wave",
            pose,
            "rig",
            PoseTransform.Identity,
            [
                new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
                new GestureRigPartBinding("hand-track", "left-hand", "pelvis", rest),
                new GestureRigPartBinding("tool-track", "tool", "left-hand", rest)
            ]);

        var tool = Assert.Single(result.RigPose.Nodes, node => node.PartId == "tool");
        Assert.Equal(rest, tool.LocalTransform);
    }

    [Fact]
    public void PreservesRootOffsetAsGestureProjectionDataInsteadOfApplyingItToRigAnchor()
    {
        var pose = GestureEvaluator.EvaluateWithSample(
            CreateGesture(),
            0.5d,
            1d,
            new GestureVariationSample(0.5d, 0.99999999d),
            new GestureVariation { MaximumLateralOffset = 0.25f });
        var result = GestureRigPoseEvaluator.Resolve(
            "wave",
            pose,
            "rig",
            PoseTransform.Identity,
            [
                new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
                new GestureRigPartBinding("hand-track", "left-hand", "pelvis", PoseTransform.Identity)
            ]);

        Assert.Equal(0.25f, result.GesturePose.RootOffset.X, 6);
        Assert.Equal(Matrix4x4.Identity, result.RigPose.RootWorldAnchor);
    }

    [Fact]
    public void RejectsUnboundGestureTracks()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5d, 1d);

        var exception = Assert.Throws<ArgumentException>(() =>
            GestureRigPoseEvaluator.Resolve(
                "wave",
                pose,
                "rig",
                PoseTransform.Identity,
                [new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity)]));

        Assert.Contains("has no rig-part binding", exception.Message);
    }

    [Fact]
    public void RejectsDuplicateTrackAndPartBindings()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5d, 1d);

        Assert.Throws<ArgumentException>(() => GestureRigPoseEvaluator.Resolve(
            "wave", pose, "rig", PoseTransform.Identity,
            [
                new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
                new GestureRigPartBinding("hips-track", "other", "pelvis", PoseTransform.Identity)
            ]));

        Assert.Throws<ArgumentException>(() => GestureRigPoseEvaluator.Resolve(
            "wave", pose, "rig", PoseTransform.Identity,
            [
                new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
                new GestureRigPartBinding("hand-track", "pelvis", "pelvis", PoseTransform.Identity)
            ]));
    }

    [Fact]
    public void RejectsMissingParentsThroughTheSharedRigTopologyValidator()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5d, 1d);

        var exception = Assert.Throws<ArgumentException>(() =>
            GestureRigPoseEvaluator.Resolve(
                "wave",
                pose,
                "rig",
                PoseTransform.Identity,
                [
                    new GestureRigPartBinding("hips-track", "pelvis", null, PoseTransform.Identity),
                    new GestureRigPartBinding("hand-track", "left-hand", "missing-parent", PoseTransform.Identity)
                ]));

        Assert.Contains("missing parent", exception.Message);
    }

    private static GestureDefinition CreateGesture() => new("wave",
    [
        new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
        {
            ["hips-track"] = PoseTransform.Identity,
            ["hand-track"] = PoseTransform.Identity
        }),
        new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
        {
            ["hips-track"] = new PoseTransform(new Vector3(2f, 0f, 0f), Quaternion.Identity, Vector3.One),
            ["hand-track"] = new PoseTransform(new Vector3(0f, 4f, 0f), Quaternion.Identity, Vector3.One)
        })
    ]);
}
