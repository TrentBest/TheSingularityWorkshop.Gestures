namespace TheSingularityWorkshop.Gestures;

/// <summary>Aggregate outcome of evaluating one declared multi-effector synchronization group.</summary>
public enum GestureActionSynchronizationStatus
{
    /// <summary>Every member affordance was accepted within the shared frame and timing window.</summary>
    Accepted,
    /// <summary>At least one member was evaluated but did not satisfy its affordance or skew requirement.</summary>
    Rejected,
    /// <summary>Tracking continuity or the shared coordinate-frame contract was interrupted.</summary>
    Interrupted
}

/// <summary>One member's independently preserved affordance result.</summary>
public readonly record struct GestureActionPhaseEvaluation(
    string PhaseId,
    string EffectorId,
    SpatialAffordanceStatus Status,
    long? ObservationTimestampNanoseconds);

/// <summary>Deterministic aggregate result for a multi-effector synchronization group.</summary>
public sealed class GestureActionSynchronizationEvaluation
{
    internal GestureActionSynchronizationEvaluation(
        string procedureId,
        string procedureVersion,
        string groupId,
        GestureActionSynchronizationStatus status,
        string? coordinateFrame,
        long? minimumObservationTimestampNanoseconds,
        long? maximumObservationTimestampNanoseconds,
        IReadOnlyList<GestureActionPhaseEvaluation> phases)
    {
        ProcedureId = procedureId;
        ProcedureVersion = procedureVersion;
        GroupId = groupId;
        Status = status;
        CoordinateFrame = coordinateFrame;
        MinimumObservationTimestampNanoseconds = minimumObservationTimestampNanoseconds;
        MaximumObservationTimestampNanoseconds = maximumObservationTimestampNanoseconds;
        Phases = phases;
    }

    /// <summary>Stable semantic identity of the evaluated procedure definition.</summary>
    public string ProcedureId { get; }
    /// <summary>Version label of the evaluated procedure definition.</summary>
    public string ProcedureVersion { get; }
    /// <summary>Identity of the synchronization group in the procedure.</summary>
    public string GroupId { get; }
    /// <summary>Accepted, rejected, or interrupted aggregate outcome.</summary>
    public GestureActionSynchronizationStatus Status { get; }
    /// <summary>Common named coordinate frame, or null when no common frame was established.</summary>
    public string? CoordinateFrame { get; }
    /// <summary>Earliest member observation timestamp when all members supplied observations.</summary>
    public long? MinimumObservationTimestampNanoseconds { get; }
    /// <summary>Latest member observation timestamp when all members supplied observations.</summary>
    public long? MaximumObservationTimestampNanoseconds { get; }
    /// <summary>Per-phase statuses in the synchronization group's declared member order.</summary>
    public IReadOnlyList<GestureActionPhaseEvaluation> Phases { get; }
}

/// <summary>
/// Evaluates host-normalized observations for one declared multi-effector synchronization group.
/// </summary>
/// <remarks>
/// Every observation must already use the same host-normalized monotonic nanosecond time basis.
/// Every affordance must use the same named coordinate frame. This evaluator does not acquire
/// devices, convert clocks or coordinates, infer physical contact, or decide Experience outcomes.
/// </remarks>
public static class GestureActionSynchronizationEvaluator
{
    /// <summary>Evaluates each member affordance and then applies the group's common-frame and skew rules.</summary>
    public static GestureActionSynchronizationEvaluation Evaluate(
        GestureActionProcedure procedure,
        string synchronizationGroupId,
        IReadOnlyDictionary<string, SpatialAffordanceDefinition> affordancesByPhaseId,
        IReadOnlyDictionary<string, GestureSpatialObservation> observationsByPhaseId,
        long evaluatedAtNanoseconds)
    {
        ArgumentNullException.ThrowIfNull(procedure);
        ArgumentException.ThrowIfNullOrWhiteSpace(synchronizationGroupId);
        ArgumentNullException.ThrowIfNull(affordancesByPhaseId);
        ArgumentNullException.ThrowIfNull(observationsByPhaseId);
        if (evaluatedAtNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(evaluatedAtNanoseconds));

        var group = procedure.SynchronizationGroups.SingleOrDefault(
            candidate => string.Equals(candidate.Id, synchronizationGroupId, StringComparison.Ordinal));
        if (group is null)
            throw new ArgumentException($"Unknown synchronization group '{synchronizationGroupId}'.", nameof(synchronizationGroupId));

        var phasesById = procedure.Phases.ToDictionary(phase => phase.Id, StringComparer.Ordinal);
        var results = new List<GestureActionPhaseEvaluation>(group.PhaseIds.Count);
        var frames = new HashSet<string>(StringComparer.Ordinal);
        var timestamps = new List<long>(group.PhaseIds.Count);
        var interrupted = false;
        var rejected = false;

        foreach (var phaseId in group.PhaseIds)
        {
            var phase = phasesById[phaseId];
            if (!affordancesByPhaseId.TryGetValue(phaseId, out var definition) || definition is null)
                throw new ArgumentException($"Missing affordance definition for phase '{phaseId}'.", nameof(affordancesByPhaseId));

            frames.Add(definition.CoordinateFrame);
            if (!observationsByPhaseId.TryGetValue(phaseId, out var observation) || observation is null)
            {
                results.Add(new GestureActionPhaseEvaluation(
                    phase.Id, phase.EffectorId, SpatialAffordanceStatus.TrackingUnavailable, null));
                interrupted = true;
                continue;
            }

            timestamps.Add(observation.TimestampNanoseconds);
            if (!string.Equals(definition.EffectorId, phase.EffectorId, StringComparison.Ordinal))
            {
                results.Add(new GestureActionPhaseEvaluation(
                    phase.Id, phase.EffectorId, SpatialAffordanceStatus.EffectorMismatch, observation.TimestampNanoseconds));
                rejected = true;
                continue;
            }

            var evaluation = SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds);
            results.Add(new GestureActionPhaseEvaluation(
                phase.Id, phase.EffectorId, evaluation.Status, observation.TimestampNanoseconds));

            if (evaluation.Status is SpatialAffordanceStatus.TrackingUnavailable
                or SpatialAffordanceStatus.ObservationStale
                or SpatialAffordanceStatus.CoordinateFrameMismatch)
                interrupted = true;
            else if (!evaluation.IsAccepted)
                rejected = true;
        }

        var commonFrame = frames.Count == 1 ? frames.Single() : null;
        if (commonFrame is null)
            interrupted = true;

        long? minimumTimestamp = timestamps.Count == group.PhaseIds.Count ? timestamps.Min() : null;
        long? maximumTimestamp = timestamps.Count == group.PhaseIds.Count ? timestamps.Max() : null;
        if (minimumTimestamp.HasValue &&
            maximumTimestamp!.Value - minimumTimestamp.Value > group.MaximumTriggerSkewNanoseconds)
            rejected = true;

        var status = interrupted
            ? GestureActionSynchronizationStatus.Interrupted
            : rejected
                ? GestureActionSynchronizationStatus.Rejected
                : GestureActionSynchronizationStatus.Accepted;

        return new GestureActionSynchronizationEvaluation(
            procedure.Id,
            procedure.Version,
            group.Id,
            status,
            commonFrame,
            minimumTimestamp,
            maximumTimestamp,
            Array.AsReadOnly(results.ToArray()));
    }
}
