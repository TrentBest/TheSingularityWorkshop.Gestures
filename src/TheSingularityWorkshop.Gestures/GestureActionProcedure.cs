namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Presentation-neutral description of an ordered, multi-effector physical procedure.
/// </summary>
/// <remarks>
/// This is an immutable definition contract only. It does not capture device input, evaluate
/// synchronization, authorize an interaction, or establish that Physics achieved an outcome.
/// Hosts own observations and rules; Physics owns contact and physical realization.
/// </remarks>
public sealed class GestureActionProcedure
{
    /// <summary>Creates a validated, ordered action procedure.</summary>
    public GestureActionProcedure(
        string id,
        string version,
        IEnumerable<GestureActionPhase> phases,
        IEnumerable<GestureActionSynchronizationGroup>? synchronizationGroups = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        ArgumentNullException.ThrowIfNull(phases);

        var phaseArray = phases.ToArray();
        if (phaseArray.Length == 0)
            throw new ArgumentException("An action procedure requires at least one phase.", nameof(phases));
        if (phaseArray.Any(static phase => phase is null))
            throw new ArgumentException("Action phases must not contain null entries.", nameof(phases));

        var phaseIds = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < phaseArray.Length; index++)
        {
            if (!phaseIds.Add(phaseArray[index].Id))
                throw new ArgumentException($"Duplicate action phase id '{phaseArray[index].Id}'.", nameof(phases));
            if (phaseArray[index].Order != index)
                throw new ArgumentException("Action phases must use contiguous zero-based order.", nameof(phases));
        }

        var groupArray = synchronizationGroups?.ToArray() ?? [];
        if (groupArray.Any(static group => group is null))
            throw new ArgumentException("Synchronization groups must not contain null entries.", nameof(synchronizationGroups));

        var groupIds = new HashSet<string>(StringComparer.Ordinal);
        var groupedPhases = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in groupArray)
        {
            if (!groupIds.Add(group.Id))
                throw new ArgumentException($"Duplicate synchronization group id '{group.Id}'.", nameof(synchronizationGroups));

            foreach (var phaseId in group.PhaseIds)
            {
                if (!phaseIds.Contains(phaseId))
                    throw new ArgumentException($"Synchronization group '{group.Id}' references unknown phase '{phaseId}'.", nameof(synchronizationGroups));
                if (!groupedPhases.Add(phaseId))
                    throw new ArgumentException($"Action phase '{phaseId}' belongs to more than one synchronization group.", nameof(synchronizationGroups));
            }
        }

        Id = id;
        Version = version;
        Phases = Array.AsReadOnly(phaseArray);
        SynchronizationGroups = Array.AsReadOnly(groupArray);
    }

    /// <summary>Stable semantic identity for the procedure definition.</summary>
    public string Id { get; }

    /// <summary>Consumer-owned version label for the procedure contract.</summary>
    public string Version { get; }

    /// <summary>Ordered, immutable action phases.</summary>
    public IReadOnlyList<GestureActionPhase> Phases { get; }

    /// <summary>Optional groups of phases whose host-reported trigger times must be compared.</summary>
    public IReadOnlyList<GestureActionSynchronizationGroup> SynchronizationGroups { get; }
}

/// <summary>
/// One ordered action phase, binding a semantic effector to an anchor and a host-defined completion key.
/// </summary>
public sealed record GestureActionPhase
{
    /// <summary>Creates a validated action phase.</summary>
    public GestureActionPhase(
        string id,
        int order,
        string effectorId,
        string anchorName,
        double availableFromProgression,
        double availableThroughProgression,
        string completionEvidenceKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(effectorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(anchorName);
        ArgumentException.ThrowIfNullOrWhiteSpace(completionEvidenceKey);
        if (order < 0)
            throw new ArgumentOutOfRangeException(nameof(order));
        if (!double.IsFinite(availableFromProgression) || availableFromProgression is < 0d or > 1d)
            throw new ArgumentOutOfRangeException(nameof(availableFromProgression));
        if (!double.IsFinite(availableThroughProgression) ||
            availableThroughProgression is < 0d or > 1d ||
            availableThroughProgression < availableFromProgression)
            throw new ArgumentOutOfRangeException(nameof(availableThroughProgression));

        Id = id;
        Order = order;
        EffectorId = effectorId;
        AnchorName = anchorName;
        AvailableFromProgression = availableFromProgression;
        AvailableThroughProgression = availableThroughProgression;
        CompletionEvidenceKey = completionEvidenceKey;
    }

    /// <summary>Stable identity within the procedure.</summary>
    public string Id { get; }

    /// <summary>Zero-based order in the procedure.</summary>
    public int Order { get; }

    /// <summary>Semantic actor effector, such as left-hand or right-hand.</summary>
    public string EffectorId { get; }

    /// <summary>Semantic anchor name from the consumer's rig or mechanism mapping.</summary>
    public string AnchorName { get; }

    /// <summary>Inclusive normalized progression at which this phase becomes available.</summary>
    public double AvailableFromProgression { get; }

    /// <summary>Inclusive normalized progression through which this phase remains available.</summary>
    public double AvailableThroughProgression { get; }

    /// <summary>Opaque host-defined key used to identify required completion evidence.</summary>
    public string CompletionEvidenceKey { get; }
}

/// <summary>
/// Declares that a set of action phases must be triggered within a host-defined timing tolerance.
/// </summary>
/// <remarks>The host supplies trigger timestamps and applies this rule; Gestures does not capture input.</remarks>
public sealed class GestureActionSynchronizationGroup
{
    /// <summary>Creates a validated multi-phase synchronization requirement.</summary>
    public GestureActionSynchronizationGroup(
        string id,
        IEnumerable<string> phaseIds,
        long maximumTriggerSkewNanoseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(phaseIds);
        if (maximumTriggerSkewNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumTriggerSkewNanoseconds));

        var ids = phaseIds.ToArray();
        if (ids.Length < 2)
            throw new ArgumentException("A synchronization group requires at least two phase ids.", nameof(phaseIds));
        if (ids.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Synchronization phase ids must not be empty.", nameof(phaseIds));
        if (ids.Distinct(StringComparer.Ordinal).Count() != ids.Length)
            throw new ArgumentException("Synchronization phase ids must be unique.", nameof(phaseIds));

        Id = id;
        PhaseIds = Array.AsReadOnly(ids);
        MaximumTriggerSkewNanoseconds = maximumTriggerSkewNanoseconds;
    }

    /// <summary>Stable identity for this synchronization requirement.</summary>
    public string Id { get; }

    /// <summary>Phase identities whose host-reported trigger times are compared.</summary>
    public IReadOnlyList<string> PhaseIds { get; }

    /// <summary>Maximum permitted difference between host-reported trigger times, in nanoseconds.</summary>
    public long MaximumTriggerSkewNanoseconds { get; }
}
