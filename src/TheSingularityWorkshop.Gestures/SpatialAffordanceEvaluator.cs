namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Evaluates a host-supplied spatial observation against a deterministic target and timing contract.
/// </summary>
/// <remarks>
/// This evaluator does not acquire or transform poses, infer physical contact, authorize an action,
/// or decide Experience outcomes. The host supplies observations in the target's declared frame;
/// Physics and the Experience remain authoritative for achieved movement and consequences.
/// </remarks>
public static class SpatialAffordanceEvaluator
{
    /// <summary>Evaluates one observation at a host-supplied monotonic timestamp.</summary>
    public static SpatialAffordanceEvaluation Evaluate(
        SpatialAffordanceDefinition definition,
        GestureSpatialObservation observation,
        long evaluatedAtNanoseconds)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(observation);
        if (evaluatedAtNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(evaluatedAtNanoseconds));

        var status = EvaluateStatus(definition, observation, evaluatedAtNanoseconds);
        return new SpatialAffordanceEvaluation(
            definition.Id,
            status,
            evaluatedAtNanoseconds,
            observation.TimestampNanoseconds);
    }

    private static SpatialAffordanceStatus EvaluateStatus(
        SpatialAffordanceDefinition definition,
        GestureSpatialObservation observation,
        long evaluatedAtNanoseconds)
    {
        if (!string.Equals(definition.EffectorId, observation.EffectorId, StringComparison.Ordinal))
            return SpatialAffordanceStatus.EffectorMismatch;

        if (!string.Equals(definition.CoordinateFrame, observation.CoordinateFrame, StringComparison.Ordinal))
            return SpatialAffordanceStatus.CoordinateFrameMismatch;

        if (observation.TrackingState != GestureTrackingState.Tracked)
            return SpatialAffordanceStatus.TrackingUnavailable;

        if (observation.TrackingConfidence < definition.MinimumTrackingConfidence)
            return SpatialAffordanceStatus.TrackingConfidenceTooLow;

        if (observation.TimestampNanoseconds > evaluatedAtNanoseconds)
            return SpatialAffordanceStatus.ObservationFromFuture;

        if (evaluatedAtNanoseconds - observation.TimestampNanoseconds > definition.MaximumObservationAgeNanoseconds)
            return SpatialAffordanceStatus.ObservationStale;

        if (evaluatedAtNanoseconds < definition.AvailableFromNanoseconds)
            return SpatialAffordanceStatus.NotYetAvailable;

        if (evaluatedAtNanoseconds >= definition.ExpiresAtNanoseconds)
            return SpatialAffordanceStatus.Expired;

        return definition.Target.Contains(observation.PositionMeters, definition.ToleranceMeters)
            ? SpatialAffordanceStatus.Accepted
            : SpatialAffordanceStatus.OutsideTarget;
    }
}
