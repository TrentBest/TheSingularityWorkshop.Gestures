namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Explicitly maps one Gesture transform track to one caller-identified articulated rig part.
/// </summary>
/// <remarks>
/// A binding is domain data supplied by the rig owner. Gestures does not infer skeleton names,
/// create part identities, or assume a humanoid hierarchy.
/// </remarks>
public sealed record GestureRigPartBinding
{
    /// <summary>Creates a validated track-to-part binding.</summary>
    public GestureRigPartBinding(
        string transformTrackName,
        string partId,
        string? parentPartId,
        PoseTransform restTransform)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformTrackName);
        ArgumentException.ThrowIfNullOrWhiteSpace(partId);
        if (parentPartId is not null && string.IsNullOrWhiteSpace(parentPartId))
            throw new ArgumentException("A parent part identity must be null or non-empty.", nameof(parentPartId));
        restTransform.ValidateFinite(nameof(restTransform));

        TransformTrackName = transformTrackName;
        PartId = partId;
        ParentPartId = parentPartId;
        RestTransform = restTransform;
    }

    /// <summary>Name of the evaluated Gesture transform track.</summary>
    public string TransformTrackName { get; }

    /// <summary>Stable part identity assigned by the rig owner.</summary>
    public string PartId { get; }

    /// <summary>Stable parent part identity, or null for the unique rig root.</summary>
    public string? ParentPartId { get; }

    /// <summary>Local transform used when the evaluated Gesture does not animate this track.</summary>
    public PoseTransform RestTransform { get; }
}

/// <summary>
/// One evaluated Gesture pose paired with its resolved articulated rig snapshot.
/// </summary>
/// <remarks>
/// Gesture progress and root projection offset remain available as Gesture evaluation data.
/// The root offset is not silently folded into the rig-to-world anchor; the host decides
/// whether and how that presentation-level offset participates in its world projection.
/// </remarks>
public sealed class EvaluatedGestureRigPose
{
    internal EvaluatedGestureRigPose(
        string gestureId,
        EvaluatedPose gesturePose,
        ResolvedArticulatedRigPose rigPose)
    {
        GestureId = gestureId;
        GesturePose = gesturePose;
        RigPose = rigPose;
    }

    /// <summary>Stable identity of the evaluated Gesture definition.</summary>
    public string GestureId { get; }

    /// <summary>Original deterministic Gesture evaluation, including progress and root offset.</summary>
    public EvaluatedPose GesturePose { get; }

    /// <summary>Resolved parent-before-child articulated pose for the caller's rig.</summary>
    public ResolvedArticulatedRigPose RigPose { get; }
}

/// <summary>
/// Bridges a deterministic Gesture evaluation into a caller-defined articulated rig pose.
/// </summary>
/// <remarks>
/// This is a CPU-side kinematic bridge only. It does not depend on Renderer or Visualize,
/// assign scene/beat/entity/resource identities, perform GPU work, or establish physical achievement.
/// </remarks>
public static class GestureRigPoseEvaluator
{
    /// <summary>Evaluates a Gesture and resolves its explicitly bound rig parts.</summary>
    public static EvaluatedGestureRigPose Evaluate(
        GestureDefinition definition,
        string rigId,
        PoseTransform rigToWorld,
        IEnumerable<GestureRigPartBinding> bindings,
        double elapsedSeconds,
        double durationSeconds,
        GestureVariation? variation = null,
        ulong identitySeed = 0,
        string? rootPartId = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        var evaluated = GestureEvaluator.Evaluate(
            definition, elapsedSeconds, durationSeconds, variation, identitySeed);
        return Resolve(definition.Id, evaluated, rigId, rigToWorld, bindings, rootPartId);
    }

    /// <summary>Resolves an already evaluated Gesture pose into an explicitly bound rig.</summary>
    public static EvaluatedGestureRigPose Resolve(
        string gestureId,
        EvaluatedPose evaluatedPose,
        string rigId,
        PoseTransform rigToWorld,
        IEnumerable<GestureRigPartBinding> bindings,
        string? rootPartId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gestureId);
        ArgumentNullException.ThrowIfNull(evaluatedPose);
        ArgumentException.ThrowIfNullOrWhiteSpace(rigId);
        ArgumentNullException.ThrowIfNull(bindings);
        rigToWorld.ValidateFinite(nameof(rigToWorld));

        var copiedBindings = bindings.ToArray();
        if (copiedBindings.Any(static binding => binding is null))
            throw new ArgumentException("Rig bindings must not contain null entries.", nameof(bindings));
        if (copiedBindings.Length == 0)
            throw new ArgumentException("At least one rig-part binding is required.", nameof(bindings));

        var trackNames = new HashSet<string>(StringComparer.Ordinal);
        var partIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var binding in copiedBindings)
        {
            if (!trackNames.Add(binding.TransformTrackName))
                throw new ArgumentException(
                    $"Gesture transform track '{binding.TransformTrackName}' is bound more than once.",
                    nameof(bindings));
            if (!partIds.Add(binding.PartId))
                throw new ArgumentException(
                    $"Rig part identity '{binding.PartId}' is bound more than once.",
                    nameof(bindings));
        }

        foreach (var trackName in evaluatedPose.LocalTransforms.Keys)
        {
            if (!trackNames.Contains(trackName))
                throw new ArgumentException(
                    $"Gesture transform track '{trackName}' has no rig-part binding.",
                    nameof(bindings));
        }

        var nodes = copiedBindings.Select(binding =>
            new ArticulatedRigNodeDefinition(
                binding.PartId,
                binding.ParentPartId,
                evaluatedPose.LocalTransforms.TryGetValue(binding.TransformTrackName, out var animated)
                    ? animated
                    : binding.RestTransform));

        var definition = new ArticulatedRigDefinition(rigId, rigToWorld, nodes, rootPartId);
        var resolved = ArticulatedRigPoseResolver.Resolve(definition);
        return new EvaluatedGestureRigPose(gestureId, evaluatedPose, resolved);
    }
}
