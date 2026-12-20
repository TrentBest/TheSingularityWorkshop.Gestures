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

    public string PartId { get; }
    public string? ParentPartId { get; }
    public PoseTransform LocalTransform { get; }
}

/// <summary>Immutable input topology for one articulated rig; identities are supplied by its consumer.</summary>
public sealed class ArticulatedRigDefinition
{
    public ArticulatedRigDefinition(string rigId, PoseTransform rootWorldTransform,
        IEnumerable<ArticulatedRigNodeDefinition> nodes)
    {
        if (string.IsNullOrWhiteSpace(rigId))
            throw new ArgumentException("Rig identity must not be empty.", nameof(rigId));
        ArgumentNullException.ThrowIfNull(nodes);
        rootWorldTransform.ValidateFinite(nameof(rootWorldTransform));

        RigId = rigId;
        RootWorldTransform = rootWorldTransform;
        Nodes = Array.AsReadOnly(nodes.ToArray());
        if (Nodes.Count == 0)
            throw new ArgumentException("A rig must contain at least one part.", nameof(nodes));
    }

    public string RigId { get; }
    public PoseTransform RootWorldTransform { get; }
    public IReadOnlyList<ArticulatedRigNodeDefinition> Nodes { get; }
}

/// <summary>One resolved part, retaining its local transform and its composed world matrix.</summary>
public readonly record struct ResolvedArticulatedRigNode(
    string PartId, string? ParentPartId, PoseTransform LocalTransform, Matrix4x4 WorldTransform);

/// <summary>Deterministic, engine-neutral pose snapshot suitable for a Renderer adapter.</summary>
public sealed class ResolvedArticulatedRigPose
{
    internal ResolvedArticulatedRigPose(string rigId, IReadOnlyList<ResolvedArticulatedRigNode> nodes)
    {
        RigId = rigId;
        Nodes = nodes;
    }

    public string RigId { get; }
    public IReadOnlyList<ResolvedArticulatedRigNode> Nodes { get; }
}

/// <summary>
/// Resolves parent-relative articulated transforms using System.Numerics row-vector composition.
/// This is kinematic pose resolution only; it does not own geometry, rendering, collision, or physical state.
/// </summary>
public static class ArticulatedRigPoseResolver
{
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

        foreach (var node in byId.Values)
        {
            if (node.ParentPartId is not null && !byId.ContainsKey(node.ParentPartId))
                throw new ArgumentException($"Part '{node.PartId}' references missing parent '{node.ParentPartId}'.", nameof(definition));
        }

        var rootMatrix = ToMatrix(definition.RootWorldTransform);
        var resolved = new Dictionary<string, Matrix4x4>(StringComparer.Ordinal);
        var output = new List<ResolvedArticulatedRigNode>(byId.Count);
        var pending = new SortedSet<string>(byId.Keys, StringComparer.Ordinal);

        while (pending.Count > 0)
        {
            var progressed = false;
            foreach (var id in pending.ToArray())
            {
                var node = byId[id];
                Matrix4x4 parentWorld;
                if (node.ParentPartId is null)
                    parentWorld = rootMatrix;
                else if (!resolved.TryGetValue(node.ParentPartId, out parentWorld))
                    continue;

                var world = ToMatrix(node.LocalTransform) * parentWorld;
                if (!IsFinite(world))
                    throw new ArgumentException($"Resolved world transform for part '{id}' is not finite.", nameof(definition));

                resolved.Add(id, world);
                output.Add(new ResolvedArticulatedRigNode(id, node.ParentPartId, node.LocalTransform, world));
                pending.Remove(id);
                progressed = true;
                break;
            }

            if (!progressed)
                throw new ArgumentException("Rig topology contains a cycle.", nameof(definition));
        }

        return new ResolvedArticulatedRigPose(definition.RigId, Array.AsReadOnly(output.ToArray()));
    }

    private static Matrix4x4 ToMatrix(PoseTransform transform)
    {
        var rotation = NormalizeOrIdentity(transform.Rotation);
        return Matrix4x4.CreateScale(transform.Scale) *
            Matrix4x4.CreateFromQuaternion(rotation) *
            Matrix4x4.CreateTranslation(transform.Position);
    }

    private static Quaternion NormalizeOrIdentity(Quaternion value)
    {
        var max = MathF.Max(MathF.Max(MathF.Abs(value.X), MathF.Abs(value.Y)),
            MathF.Max(MathF.Abs(value.Z), MathF.Abs(value.W)));
        if (max < 1e-6f)
            return Quaternion.Identity;
        var scaled = new Quaternion(value.X / max, value.Y / max, value.Z / max, value.W / max);
        return Quaternion.Normalize(scaled);
    }

    private static bool IsFinite(Matrix4x4 m) =>
        float.IsFinite(m.M11) && float.IsFinite(m.M12) && float.IsFinite(m.M13) && float.IsFinite(m.M14) &&
        float.IsFinite(m.M21) && float.IsFinite(m.M22) && float.IsFinite(m.M23) && float.IsFinite(m.M24) &&
        float.IsFinite(m.M31) && float.IsFinite(m.M32) && float.IsFinite(m.M33) && float.IsFinite(m.M34) &&
        float.IsFinite(m.M41) && float.IsFinite(m.M42) && float.IsFinite(m.M43) && float.IsFinite(m.M44);
}
