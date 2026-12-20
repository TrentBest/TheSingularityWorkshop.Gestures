using System.Collections.ObjectModel;
using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>One caller-identified articulated part expressed relative to its parent.</summary>
public sealed record ArticulatedRigNodeDefinition
{
    public ArticulatedRigNodeDefinition(string partId, string? parentPartId, PoseTransform localTransform)
    {
        if (string.IsNullOrWhiteSpace(partId))
            throw new ArgumentException("Part identity must not be empty.", nameof(partId));
        if (parentPartId is not null && string.IsNullOrWhiteSpace(parentPartId))
            throw new ArgumentException("A parent identity must be null or non-empty.", nameof(parentPartId));
        localTransform.ValidateFinite(nameof(localTransform));
        PartId = partId;
        ParentPartId = parentPartId;
        LocalTransform = localTransform;
    }

    /// <summary>Stable part identity supplied by the rig owner.</summary>
    public string PartId { get; }

    /// <summary>Stable parent identity, or null for the unique root.</summary>
    public string? ParentPartId { get; }

    /// <summary>Transform from this part's local space into its parent's local space.</summary>
    public PoseTransform LocalTransform { get; }
}

/// <summary>
/// Immutable input topology for one articulated rig. The root transform maps the rig reference
/// frame into world coordinates; the root part is relative to that frame, and children are parent-relative.
/// </summary>
public sealed class ArticulatedRigDefinition
{
    public ArticulatedRigDefinition(
        string rigId,
        PoseTransform rootWorldTransform,
        IEnumerable<ArticulatedRigNodeDefinition> nodes,
        string? rootPartId = null)
    {
        if (string.IsNullOrWhiteSpace(rigId))
            throw new ArgumentException("Rig identity must not be empty.", nameof(rigId));
        if (rootPartId is not null && string.IsNullOrWhiteSpace(rootPartId))
            throw new ArgumentException("Root part identity must be null or non-empty.", nameof(rootPartId));
        ArgumentNullException.ThrowIfNull(nodes);
        rootWorldTransform.ValidateFinite(nameof(rootWorldTransform));

        var copiedNodes = nodes.ToArray();
        if (copiedNodes.Any(node => node is null))
            throw new ArgumentException("Rig nodes must not contain null entries.", nameof(nodes));
        if (copiedNodes.Length == 0)
            throw new ArgumentException("A rig must contain at least one part.", nameof(nodes));

        RigId = rigId;
        RootWorldTransform = rootWorldTransform;
        RootPartId = rootPartId;
        Nodes = Array.AsReadOnly(copiedNodes);
    }

    /// <summary>Stable caller-supplied rig identity.</summary>
    public string RigId { get; }

    /// <summary>Transform from the rig reference frame into world space.</summary>
    public PoseTransform RootWorldTransform { get; }

    /// <summary>Optional explicit root identity; otherwise the unique parentless node is selected.</summary>
    public string? RootPartId { get; }

    /// <summary>Defensively copied part definitions.</summary>
    public IReadOnlyList<ArticulatedRigNodeDefinition> Nodes { get; }
}

/// <summary>One resolved part, retaining its local transform and composed world matrix.</summary>
public readonly record struct ResolvedArticulatedRigNode(
    string PartId,
    string? ParentPartId,
    PoseTransform LocalTransform,
    Matrix4x4 WorldTransform);

/// <summary>Deterministic, engine-neutral pose snapshot suitable for a Renderer adapter.</summary>
public sealed class ResolvedArticulatedRigPose
{
    internal ResolvedArticulatedRigPose(
        string rigId,
        string rootPartId,
        PoseTransform rootWorldTransform,
        Matrix4x4 rootWorldAnchor,
        IReadOnlyList<ResolvedArticulatedRigNode> nodes)
    {
        RigId = rigId;
        RootPartId = rootPartId;
        RootWorldTransform = rootWorldTransform;
        RootWorldAnchor = rootWorldAnchor;
        Nodes = new ReadOnlyCollection<ResolvedArticulatedRigNode>(nodes.ToArray());
    }

    /// <summary>Stable caller-supplied rig identity.</summary>
    public string RigId { get; }

    /// <summary>Stable caller-supplied identity of the unique root part.</summary>
    public string RootPartId { get; }

    /// <summary>Rig-reference-frame-to-world anchor supplied by the rig owner.</summary>
    public PoseTransform RootWorldTransform { get; }

    /// <summary>Matrix form of the rig-to-world anchor using System.Numerics conventions.</summary>
    public Matrix4x4 RootWorldAnchor { get; }

    /// <summary>Resolved parts in deterministic parent-before-child order.</summary>
    public IReadOnlyList<ResolvedArticulatedRigNode> Nodes { get; }
}

/// <summary>
/// Resolves parent-relative articulated transforms using System.Numerics row-vector composition.
/// This is kinematic pose resolution only; it does not own geometry, rendering, collision, or physical state.
/// </summary>
public static class ArticulatedRigPoseResolver
{
    /// <summary>
    /// Resolves one rooted hierarchy. Each local matrix is multiplied by its parent's world matrix;
    /// the root local matrix is multiplied by the caller-supplied rig-to-world anchor.
    /// </summary>
    /// <exception cref="ArgumentException">The identity, root, topology, or transforms are invalid.</exception>
    public static ResolvedArticulatedRigPose Resolve(ArticulatedRigDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var byId = new Dictionary<string, ArticulatedRigNodeDefinition>(StringComparer.Ordinal);
        foreach (var node in definition.Nodes)
        {
            if (!byId.TryAdd(node.PartId, node))
                throw new ArgumentException($"Duplicate rig part identity '{node.PartId}'.", nameof(definition));
        }

        var roots = byId.Values.Where(node => node.ParentPartId is null).ToArray();
        if (roots.Length != 1)
            throw new ArgumentException($"A rig must have exactly one root; found {roots.Length}.", nameof(definition));

        var root = roots[0];
        if (definition.RootPartId is not null &&
            !StringComparer.Ordinal.Equals(definition.RootPartId, root.PartId))
            throw new ArgumentException(
                $"Configured root '{definition.RootPartId}' does not match the unique parentless part '{root.PartId}'.",
                nameof(definition));

        foreach (var node in byId.Values)
        {
            if (node.ParentPartId is not null && !byId.ContainsKey(node.ParentPartId))
                throw new ArgumentException(
                    $"Part '{node.PartId}' references missing parent '{node.ParentPartId}'.",
                    nameof(definition));
        }

        var rootAnchor = ToMatrix(definition.RootWorldTransform);
        var children = byId.Keys.ToDictionary(
            id => id,
            _ => new List<string>(),
            StringComparer.Ordinal);
        foreach (var node in byId.Values)
        {
            if (node.ParentPartId is not null)
                children[node.ParentPartId].Add(node.PartId);
        }

        foreach (var childIds in children.Values)
            childIds.Sort(StringComparer.Ordinal);

        var resolved = new Dictionary<string, Matrix4x4>(StringComparer.Ordinal);
        var output = new List<ResolvedArticulatedRigNode>(byId.Count);
        var ready = new SortedSet<string>(StringComparer.Ordinal) { root.PartId };

        while (ready.Count > 0)
        {
            var id = ready.Min!;
            ready.Remove(id);
            var node = byId[id];
            var local = ToMatrix(node.LocalTransform);
            var world = node.ParentPartId is null
                ? local * rootAnchor
                : local * resolved[node.ParentPartId];

            if (!IsFinite(world))
                throw new ArgumentException(
                    $"Resolved world transform for part '{id}' is not finite.",
                    nameof(definition));

            resolved.Add(id, world);
            output.Add(new ResolvedArticulatedRigNode(
                node.PartId,
                node.ParentPartId,
                node.LocalTransform,
                world));

            foreach (var childId in children[id])
                ready.Add(childId);
        }

        if (output.Count != byId.Count)
            throw new ArgumentException(
                "Rig topology contains a cycle or parts disconnected from its root.",
                nameof(definition));

        return new ResolvedArticulatedRigPose(
            definition.RigId,
            root.PartId,
            definition.RootWorldTransform,
            rootAnchor,
            output);
    }

    private static Matrix4x4 ToMatrix(PoseTransform transform)
    {
        var rotation = NormalizeOrIdentity(transform.Rotation);
        return Matrix4x4.CreateScale(transform.Scale)
            * Matrix4x4.CreateFromQuaternion(rotation)
            * Matrix4x4.CreateTranslation(transform.Position);
    }

    private static Quaternion NormalizeOrIdentity(Quaternion value)
    {
        var max = MathF.Max(
            MathF.Max(MathF.Abs(value.X), MathF.Abs(value.Y)),
            MathF.Max(MathF.Abs(value.Z), MathF.Abs(value.W)));
        if (max < 1e-6f)
            return Quaternion.Identity;

        var scaled = new Quaternion(
            value.X / max,
            value.Y / max,
            value.Z / max,
            value.W / max);
        return Quaternion.Normalize(scaled);
    }

    private static bool IsFinite(Matrix4x4 matrix) =>
        float.IsFinite(matrix.M11) && float.IsFinite(matrix.M12)
        && float.IsFinite(matrix.M13) && float.IsFinite(matrix.M14)
        && float.IsFinite(matrix.M21) && float.IsFinite(matrix.M22)
        && float.IsFinite(matrix.M23) && float.IsFinite(matrix.M24)
        && float.IsFinite(matrix.M31) && float.IsFinite(matrix.M32)
        && float.IsFinite(matrix.M33) && float.IsFinite(matrix.M34)
        && float.IsFinite(matrix.M41) && float.IsFinite(matrix.M42)
        && float.IsFinite(matrix.M43) && float.IsFinite(matrix.M44);
}
