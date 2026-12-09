namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Immutable target, effector, confidence, and opportunity-window requirements for one affordance.
/// </summary>
public sealed class SpatialAffordanceDefinition
{
    /// <summary>Creates a validated spatial affordance definition.</summary>
    public SpatialAffordanceDefinition(
        string id,
        string effectorId,
        string coordinateFrame,
        SpatialTargetRegion target,
        float toleranceMeters,
        double minimumTrackingConfidence,
        long availableFromNanoseconds,
        long expiresAtNanoseconds,
        long maximumObservationAgeNanoseconds)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(effectorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrame);
        ArgumentNullException.ThrowIfNull(target);
        if (!float.IsFinite(toleranceMeters) || toleranceMeters < 0f)
            throw new ArgumentOutOfRangeException(nameof(toleranceMeters));
        if (!double.IsFinite(minimumTrackingConfidence) || minimumTrackingConfidence is < 0d or > 1d)
            throw new ArgumentOutOfRangeException(nameof(minimumTrackingConfidence));
        if (availableFromNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(availableFromNanoseconds));
        if (expiresAtNanoseconds <= availableFromNanoseconds)
            throw new ArgumentOutOfRangeException(nameof(expiresAtNanoseconds), "Expiry must follow availability.");
        if (maximumObservationAgeNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(maximumObservationAgeNanoseconds));

        Id = id;
        EffectorId = effectorId;
        CoordinateFrame = coordinateFrame;
        Target = target;
        ToleranceMeters = toleranceMeters;
        MinimumTrackingConfidence = minimumTrackingConfidence;
        AvailableFromNanoseconds = availableFromNanoseconds;
        ExpiresAtNanoseconds = expiresAtNanoseconds;
        MaximumObservationAgeNanoseconds = maximumObservationAgeNanoseconds;
    }

    /// <summary>Stable semantic identity for this affordance definition.</summary>
    public string Id { get; }
    /// <summary>Required semantic effector identity.</summary>
    public string EffectorId { get; }
    /// <summary>Required named coordinate frame.</summary>
    public string CoordinateFrame { get; }
    /// <summary>Target volume.</summary>
    public SpatialTargetRegion Target { get; }
    /// <summary>Uniform spatial tolerance in metres applied outside the target volume.</summary>
    public float ToleranceMeters { get; }
    /// <summary>Minimum host tracking confidence in [0, 1].</summary>
    public double MinimumTrackingConfidence { get; }
    /// <summary>Inclusive start of the affordance's monotonic availability window.</summary>
    public long AvailableFromNanoseconds { get; }
    /// <summary>Exclusive end of the affordance's monotonic availability window.</summary>
    public long ExpiresAtNanoseconds { get; }
    /// <summary>Maximum permitted observation age at evaluation time, in nanoseconds.</summary>
    public long MaximumObservationAgeNanoseconds { get; }
}
