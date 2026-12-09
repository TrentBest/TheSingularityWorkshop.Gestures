namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic outcome of evaluating one host observation against a spatial affordance.</summary>
public enum SpatialAffordanceStatus
{
    /// <summary>The tracked effector is inside the accepted target region and opportunity window.</summary>
    Accepted,
    /// <summary>The observation belongs to a different semantic effector.</summary>
    EffectorMismatch,
    /// <summary>The observation and target use different named coordinate frames.</summary>
    CoordinateFrameMismatch,
    /// <summary>The host reports that the effector is not tracked or has been lost.</summary>
    TrackingUnavailable,
    /// <summary>The observation confidence is below the affordance's declared minimum.</summary>
    TrackingConfidenceTooLow,
    /// <summary>The observation timestamp is later than the evaluation timestamp.</summary>
    ObservationFromFuture,
    /// <summary>The observation is older than the affordance's maximum accepted age.</summary>
    ObservationStale,
    /// <summary>The affordance's availability window has not started.</summary>
    NotYetAvailable,
    /// <summary>The affordance's exclusive expiry boundary has been reached.</summary>
    Expired,
    /// <summary>The observed position is outside the target region and its declared tolerance.</summary>
    OutsideTarget
}
