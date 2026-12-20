using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class ArticulatedRigPoseResolverTests
{
    [Fact]
    public void ResolvesNestedLocalTransformsIntoWorldSpace()
    {
        var definition = new ArticulatedRigDefinition("test-rig", PoseTransform.Identity,
        [
            Node("hand", "forearm", new(new(1, 0, 0), Quaternion.Identity, Vector3.One)),
            Node("root", null, new(new(10, 0, 0), Quaternion.CreateFromAxisAngle(Vector3.UnitZ, MathF.PI / 2), new(2, 2, 2))),
            Node("forearm", "root", new(new(1, 0, 0), Quaternion.Identity, Vector3.One))
        ]);

        var pose = ArticulatedRigPoseResolver.Resolve(definition);
        var hand = Assert.Single(pose.Nodes.Where(node => node.PartId == "hand"));
        var position = Vector3.Transform(Vector3.Zero, hand.WorldTransform);

        Assert.Equal(10f, position.X, 4);
        Assert.Equal(4f, position.Y, 4);
        Assert.Equal(0f, position.Z, 4);
        Assert.Equal("root", hand.ParentPartId);
    }

    [Fact]
    public void OutputIsDeterministicAndParentBeforeChildRegardlessOfInputOrder()
    {
        var a = ArticulatedRigPoseResolver.Resolve(new("rig", PoseTransform.Identity,
            [Node("z-child", "a-root", PoseTransform.Identity), Node("a-root", null, PoseTransform.Identity)]));
        var b = ArticulatedRigPoseResolver.Resolve(new("rig", PoseTransform.Identity,
            [Node("a-root", null, PoseTransform.Identity), Node("z-child", "a-root", PoseTransform.Identity)]));

        Assert.Equal(new[] { "a-root", "z-child" }, a.Nodes.Select(node => node.PartId));
        Assert.Equal(a.Nodes.ToArray(), b.Nodes.ToArray());
    }

    [Fact]
    public void RejectsDuplicatePartIdentities()
    {
        var definition = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
            [Node("root", null, PoseTransform.Identity), Node("root", null, PoseTransform.Identity)]);
        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(definition));
    }

    [Fact]
    public void RejectsMissingParentAndCyclicTopology()
    {
        var missing = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
            [Node("root", null, PoseTransform.Identity), Node("child", "absent", PoseTransform.Identity)]);
        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(missing));

        var cycle = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
            [Node("a", "b", PoseTransform.Identity), Node("b", "a", PoseTransform.Identity)]);
        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(cycle));
    }

    [Fact]
    public void RejectsMultipleRoots()
    {
        var definition = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
            [Node("a", null, PoseTransform.Identity), Node("b", null, PoseTransform.Identity)]);
        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(definition));
    }

    private static ArticulatedRigNodeDefinition Node(string id, string? parent, PoseTransform local) =>
        new(id, parent, local);
}
