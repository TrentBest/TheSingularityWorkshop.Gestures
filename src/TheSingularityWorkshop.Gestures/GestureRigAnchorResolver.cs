using System.Collections.ObjectModel;
using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>Explicitly maps a semantic Gesture anchor to a caller-owned articulated rig part.</summary>
public sealed record GestureRigAnchorBinding
{
    public GestureRigAnchorBinding(string anchorName, string partId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(anchorName);
        ArgumentException.ThrowIfNullOrWhiteSpace(partId);
        AnchorName = anchorName;
        PartId = partId;
    }

    /// <summary>Semantic anchor identity from the Gesture definition.</summary>
    public string AnchorName { get; }

    /// <summary>Caller-owned part identity in the resolved rig.</summary>
    public string PartId { get; }
}

/// <summary>One semantic anchor resolved into world space through its mapped rig part.</summary>
public readonly record struct ResolvedGestureAnchor(
    string Name,
    string ParentPartId,
    PoseTransform LocalTransform,
    Matrix4x4 WorldTransform);

/// <summary>Immutable resolved semantic anchors for one evaluated rig pose.</summary>
public sealed class ResolvedGestureAnchorSet
{
    internal ResolvedGestureAnchorSet(
        string rigId,
        IReadOnlyList<ResolvedGestureAnchor> anchors,
        string? gestureId = null)
    {
        RigId = rigId;
        GestureId = gestureId;
        Anchors = new ReadOnlyCollection<ResolvedGestureAnchor>(anchors.ToArray());
    }

    /// <summary>Identity of the rig snapshot used for resolution.</summary>
    public string RigId { get; }

    /// <summary>Identity of the source Gesture, or null when resolving an unassociated anchor collection.</summary>
    public string? GestureId { get; }

    /// <summary>Resolved anchors in the source Gesture's declared order.</summary>
    public IReadOnlyList<ResolvedGestureAnchor> Anchors { get; }
}

/// <summary>
/// Resolves semantic Gesture anchors through explicit caller-owned mappings into a rig snapshot.
/// </summary>
/// <remarks>
/// Anchor names and rig part identities are intentionally separate. This bridge does not infer
/// anatomy, choose a parent, or alter the rig; it only composes the anchor's local offset with
/// the already-resolved world transform of the explicitly mapped part.
/// </remarks>
public static class GestureRigAnchorResolver
{
    /// <summary>Resolves every declared anchor using exactly one explicit part binding.</summary>
    public static ResolvedGestureAnchorSet Resolve(
        IEnumerable<GestureAnchor> anchors,
        ResolvedArticulatedRigPose rigPose,
        IEnumerable<GestureRigAnchorBinding> bindings)
    {
        ArgumentNullException.ThrowIfNull(anchors);
        ArgumentNullException.ThrowIfNull(rigPose);
        ArgumentNullException.ThrowIfNull(bindings);

        var copiedAnchors = anchors.ToArray();
        if (copiedAnchors.Any(static anchor => anchor is null))
            throw new ArgumentException("Gesture anchors must not contain null entries.", nameof(anchors));

        var copiedBindings = bindings.ToArray();
        if (copiedBindings.Any(static binding => binding is null))
            throw new ArgumentException("Anchor bindings must not contain null entries.", nameof(bindings));

        var anchorsByName = new Dictionary<string, GestureAnchor>(StringComparer.Ordinal);
        foreach (var anchor in copiedAnchors)
        {
            anchor.Validate();
            if (!anchorsByName.TryAdd(anchor.Name, anchor))
                throw new ArgumentException($"Duplicate Gesture anchor '{anchor.Name}'.", nameof(anchors));
        }

        var partByAnchor = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var binding in copiedBindings)
        {
            if (!partByAnchor.TryAdd(binding.AnchorName, binding.PartId))
                throw new ArgumentException(
                    $"Gesture anchor '{binding.AnchorName}' is bound more than once.", nameof(bindings));
            if (!anchorsByName.ContainsKey(binding.AnchorName))
                throw new ArgumentException(
                    $"Binding references unknown Gesture anchor '{binding.AnchorName}'.", nameof(bindings));
        }

        var nodesById = rigPose.Nodes.ToDictionary(node => node.PartId, StringComparer.Ordinal);
        var resolved = new List<ResolvedGestureAnchor>(copiedAnchors.Length);
        foreach (var anchor in copiedAnchors)
        {
            if (!partByAnchor.TryGetValue(anchor.Name, out var partId))
                throw new ArgumentException(
                    $"Gesture anchor '{anchor.Name}' has no rig-part binding.", nameof(bindings));
            if (!nodesById.TryGetValue(partId, out var parent))
                throw new ArgumentException(
                    $"Gesture anchor '{anchor.Name}' references missing rig part '{partId}'.", nameof(bindings));

            var world = ToMatrix(anchor.LocalTransform) * parent.WorldTransform;
            if (!IsFinite(world))
                throw new ArgumentException(
                    $"Resolved world transform for Gesture anchor '{anchor.Name}' is not finite.",
                    nameof(anchors));

            resolved.Add(new ResolvedGestureAnchor(
                anchor.Name, partId, anchor.LocalTransform, world));
        }

        return new ResolvedGestureAnchorSet(rigPose.RigId, resolved);
    }


    /// <summary>
    /// Resolves the semantic anchors declared by a Gesture against its already evaluated rig pose.
    /// </summary>
    /// <remarks>
    /// This overload keeps the Gesture identity and the evaluated rig snapshot together at the
    /// consumer boundary. The caller still supplies every semantic-anchor-to-part mapping.
    /// </remarks>
    public static ResolvedGestureAnchorSet Resolve(
        GestureDefinition definition,
        EvaluatedGestureRigPose evaluatedRigPose,
        IEnumerable<GestureRigAnchorBinding> bindings)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(evaluatedRigPose);
        if (!StringComparer.Ordinal.Equals(definition.Id, evaluatedRigPose.GestureId))
            throw new ArgumentException(
                $"Evaluated rig pose belongs to Gesture '{evaluatedRigPose.GestureId}', not '{definition.Id}'.",
                nameof(evaluatedRigPose));

        var resolved = Resolve(definition.Anchors, evaluatedRigPose.RigPose, bindings);
        return new ResolvedGestureAnchorSet(
            resolved.RigId, resolved.Anchors, evaluatedRigPose.GestureId);
    }

    private static Matrix4x4 ToMatrix(PoseTransform transform)
    {
        var rotation = transform.Rotation;
        var max = MathF.Max(
            MathF.Max(MathF.Abs(rotation.X), MathF.Abs(rotation.Y)),
            MathF.Max(MathF.Abs(rotation.Z), MathF.Abs(rotation.W)));
        if (max < 1e-6f)
        {
            rotation = Quaternion.Identity;
        }
        else
        {
            var scaled = new Quaternion(
                rotation.X / max, rotation.Y / max, rotation.Z / max, rotation.W / max);
            rotation = Quaternion.Normalize(scaled);
        }

        return Matrix4x4.CreateScale(transform.Scale)
            * Matrix4x4.CreateFromQuaternion(rotation)
            * Matrix4x4.CreateTranslation(transform.Position);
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
