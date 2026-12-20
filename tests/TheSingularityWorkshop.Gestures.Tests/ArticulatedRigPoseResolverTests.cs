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
        var hand = Assert.Single(pose.Nodes, node => node.PartId == "hand");
        var position = Vector3.Transform(Vector3.Zero, hand.WorldTransform);

        Assert.Equal(10f, position.X, 4);
        Assert.Equal(4f, position.Y, 4);
        Assert.Equal(0f, position.Z, 4);
        Assert.Equal("forearm", hand.ParentPartId);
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

    [Fact]
    public void SnapshotCarriesExplicitRootIdentityAndWorldAnchor()
    {
        var anchor = new PoseTransform(new(7, 8, 9),
            Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.25f), new(2, 3, 4));
        var definition = new ArticulatedRigDefinition("rig", anchor,
            [Node("root", null, PoseTransform.Identity)], "root");

        var pose = ArticulatedRigPoseResolver.Resolve(definition);

        Assert.Equal("root", pose.RootPartId);
        Assert.Equal(anchor, pose.RootWorldTransform);
        var expectedPoint = Vector3.Transform(new Vector3(1, 0, 0),
            Matrix4x4.CreateScale(anchor.Scale)
            * Matrix4x4.CreateFromQuaternion(anchor.Rotation)
            * Matrix4x4.CreateTranslation(anchor.Position));
        var actualPoint = Vector3.Transform(new Vector3(1, 0, 0), pose.RootWorldAnchor);
        Assert.InRange(Vector3.Distance(expectedPoint, actualPoint), 0f, 1e-5f);
    }

    [Fact]
    public void RejectsConfiguredRootThatDoesNotMatchUniqueParentlessPart()
    {
        var definition = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
            [Node("actual-root", null, PoseTransform.Identity)], "other-root");

        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(definition));
    }

    [Fact]
    public void RejectsDisconnectedCycleEvenWhenAValidRootExists()
    {
        var definition = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
        [
            Node("root", null, PoseTransform.Identity),
            Node("cycle-a", "cycle-b", PoseTransform.Identity),
            Node("cycle-b", "cycle-a", PoseTransform.Identity)
        ]);

        var exception = Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(definition));
        Assert.Contains("cycle", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectsNullNodeEntriesAtDefinitionBoundary()
    {
        var nodes = new ArticulatedRigNodeDefinition[]
        {
            Node("root", null, PoseTransform.Identity),
            null!
        };

        Assert.Throws<ArgumentException>(() =>
            new ArticulatedRigDefinition("rig", PoseTransform.Identity, nodes));
    }

    [Fact]
    public void RejectsResolvedWorldTransformOverflow()
    {
        var definition = new ArticulatedRigDefinition("rig", PoseTransform.Identity,
        [
            Node("root", null, new(new(float.MaxValue, 0, 0), Quaternion.Identity, Vector3.One)),
            Node("child", "root", new(new(float.MaxValue, 0, 0), Quaternion.Identity, Vector3.One))
        ]);

        Assert.Throws<ArgumentException>(() => ArticulatedRigPoseResolver.Resolve(definition));
    }

    private static ArticulatedRigNodeDefinition Node(string id, string? parent, PoseTransform local) =>
        new(id, parent, local);
}
