using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureRigAnchorResolverTests
{

    [Fact]
    public void ResolvesGestureAnchorsFromTheMatchingEvaluatedRigPose()
    {
        var gesture = new GestureDefinition("mime.test-contact",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["hand-track"] = PoseTransform.Identity
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["hand-track"] = new PoseTransform(new(0, 2, 0), Quaternion.Identity, Vector3.One)
            })
        ],
        [
            new GestureAnchor("hand.contact", "hand-track",
                new PoseTransform(new(0, 0, .5f), Quaternion.Identity, Vector3.One))
        ]);
        var evaluated = GestureRigPoseEvaluator.Evaluate(
            gesture, "performer.rig", PoseTransform.Identity,
            [new GestureRigPartBinding("hand-track", "left-hand", null, PoseTransform.Identity)],
            elapsedSeconds: 1d, durationSeconds: 1d);

        var anchors = GestureRigAnchorResolver.Resolve(
            gesture, evaluated,
            [new GestureRigAnchorBinding("hand.contact", "left-hand")]);

        var anchor = Assert.Single(anchors.Anchors);
        Assert.Equal("mime.test-contact", evaluated.GestureId);
        Assert.Equal("mime.test-contact", anchors.GestureId);
        Assert.Equal("performer.rig", anchors.RigId);
        Assert.Equal(new Vector3(0, 2, .5f),
            Vector3.Transform(Vector3.Zero, anchor.WorldTransform));
    }

    [Fact]
    public void RejectsGestureDefinitionThatDoesNotMatchEvaluatedRigPose()
    {
        var original = new GestureDefinition("original",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform> { ["hand"] = PoseTransform.Identity }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform> { ["hand"] = PoseTransform.Identity })
        ]);
        var other = new GestureDefinition("other",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform> { ["hand"] = PoseTransform.Identity }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform> { ["hand"] = PoseTransform.Identity })
        ]);
        var evaluated = GestureRigPoseEvaluator.Evaluate(
            original, "rig", PoseTransform.Identity,
            [new GestureRigPartBinding("hand", "hand-part", null, PoseTransform.Identity)],
            0d, 1d);

        var exception = Assert.Throws<ArgumentException>(() =>
            GestureRigAnchorResolver.Resolve(other, evaluated, []));

        Assert.Contains("belongs to Gesture 'original'", exception.Message);
    }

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

    [Fact]
    public void RejectsFiniteAnchorAndRigTransformsWhoseCompositionOverflows()
    {
        var rig = ArticulatedRigPoseResolver.Resolve(new ArticulatedRigDefinition(
            "large-scale.rig", PoseTransform.Identity,
            [new ArticulatedRigNodeDefinition(
                "root", null,
                new PoseTransform(Vector3.Zero, Quaternion.Identity, new Vector3(1e20f)))]));
        var anchor = new GestureAnchor(
            "extreme-offset", "root-track",
            new PoseTransform(Vector3.Zero, Quaternion.Identity, new Vector3(1e20f)));

        var exception = Assert.Throws<ArgumentException>(() =>
            GestureRigAnchorResolver.Resolve(
                [anchor], rig,
                [new GestureRigAnchorBinding("extreme-offset", "root")]));

        Assert.Contains("Resolved world transform", exception.Message);
        Assert.Contains("not finite", exception.Message);
    }
}
