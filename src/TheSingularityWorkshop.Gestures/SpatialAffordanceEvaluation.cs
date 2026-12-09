namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic result for one affordance/observation evaluation.</summary>
public readonly record struct SpatialAffordanceEvaluation(
    string AffordanceId,
    SpatialAffordanceStatus Status,
    long EvaluatedAtNanoseconds,
    long ObservationTimestampNanoseconds)
{
    /// <summary>Whether the observation satisfies every declared affordance requirement.</summary>
    public bool IsAccepted => Status == SpatialAffordanceStatus.Accepted;
}
