using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureRigAnchorResolverTests
{
    [Fact]
    public void ResolvesSemanticAnchorThroughExplicitPartMapping()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "quadruped.rig",
            new PoseTransform(new(10, 0, 0), Quaternion.Identity, Vector3.One),
            [
                new ArticulatedRigNodeDefinition("axial-root", null,
                    new PoseTransform(new(0, 2, 0), Quaternion.Identity, Vector3.One)),
                new ArticulatedRigNodeDefinition("left-forelimb", "axial-root",
                    new PoseTransform(new(0, 1, 0), Quaternion.Identity, Vector3.One))
            ]));
        var anchor = new GestureAnchor("left-paw.contact", "paw-track",
            new PoseTransform(new(0, 0, 3), Quaternion.Identity, Vector3.One));

        var result = GestureRigAnchorResolver.Resolve(
            [anchor],
            rig,
            [new GestureRigAnchorBinding("left-paw.contact", "left-forelimb")]);

        var resolved = Assert.Single(result.Anchors);
        Assert.Equal("quadruped.rig", result.RigId);
        Assert.Equal("left-forelimb", resolved.ParentPartId);
        Assert.Equal(new Vector3(10, 3, 3),
            Vector3.Transform(Vector3.Zero, resolved.WorldTransform));
    }

    [Fact]
    public void PreservesAnchorDeclarationOrderAndAllowsMultipleAnchorsOnOnePart()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "mechanism.rig", PoseTransform.Identity,
            [new ArticulatedRigNodeDefinition("carriage", null, PoseTransform.Identity)]));
        var anchors = new[]
        {
            new GestureAnchor("front", "front-track", PoseTransform.Identity),
            new GestureAnchor("rear", "rear-track",
                new PoseTransform(new(0, 0, -2), Quaternion.Identity, Vector3.One))
        };

        var result = GestureRigAnchorResolver.Resolve(anchors, rig,
        [
            new GestureRigAnchorBinding("front", "carriage"),
            new GestureRigAnchorBinding("rear", "carriage")
        ]);

        Assert.Equal(new[] { "front", "rear" }, result.Anchors.Select(anchor => anchor.Name));
        Assert.All(result.Anchors, anchor => Assert.Equal("carriage", anchor.ParentPartId));
    }

    [Fact]
    public void RejectsMissingAnchorBinding()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "rig", PoseTransform.Identity,
            [new ArticulatedRigNodeDefinition("root", null, PoseTransform.Identity)]));

        var exception = Assert.Throws<ArgumentException>(() =>
            GestureRigAnchorResolver.Resolve(
                [new GestureAnchor("grip", "hand-track", PoseTransform.Identity)],
                rig, []));

        Assert.Contains("has no rig-part binding", exception.Message);
    }

    [Fact]
    public void RejectsUnknownAnchorAndMissingRigPartBindings()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "rig", PoseTransform.Identity,
            [new ArticulatedRigNodeDefinition("root", null, PoseTransform.Identity)]));
        var anchor = new GestureAnchor("grip", "hand-track", PoseTransform.Identity);

        Assert.Throws<ArgumentException>(() => GestureRigAnchorResolver.Resolve(
            [anchor], rig, [new GestureRigAnchorBinding("other", "root")]));

        var missingPart = Assert.Throws<ArgumentException>(() =>
            GestureRigAnchorResolver.Resolve(
                [anchor], rig, [new GestureRigAnchorBinding("grip", "hand")]));
        Assert.Contains("missing rig part", missingPart.Message);
    }

    [Fact]
    public void RejectsDuplicateAnchorBindings()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "rig", PoseTransform.Identity,
            [new ArticulatedRigNodeDefinition("root", null, PoseTransform.Identity)]));
        var anchor = new GestureAnchor("grip", "hand-track", PoseTransform.Identity);

        Assert.Throws<ArgumentException>(() => GestureRigAnchorResolver.Resolve(
            [anchor], rig,
            [
                new GestureRigAnchorBinding("grip", "root"),
                new GestureRigAnchorBinding("grip", "root")
            ]));
    }
}
