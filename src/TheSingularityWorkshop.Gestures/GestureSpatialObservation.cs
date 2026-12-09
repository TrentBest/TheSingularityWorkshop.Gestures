using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// One host-supplied, timestamped observation of a semantic effector in a named coordinate frame.
/// </summary>
/// <remarks>
/// Positions are expressed in metres. The host owns device acquisition, clock conversion,
/// and coordinate-frame transforms; Gestures compares only observations already expressed
/// in the target's declared frame.
/// </remarks>
public sealed class GestureSpatialObservation
{
    /// <summary>Creates a validated spatial observation.</summary>
    public GestureSpatialObservation(
        string effectorId,
        long timestampNanoseconds,
        string coordinateFrame,
        Vector3 positionMeters,
        double trackingConfidence,
        GestureTrackingState trackingState)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(effectorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrame);
        if (timestampNanoseconds < 0)
            throw new ArgumentOutOfRangeException(nameof(timestampNanoseconds));
        if (!IsFinite(positionMeters))
            throw new ArgumentOutOfRangeException(nameof(positionMeters), "Position components must be finite.");
        if (!double.IsFinite(trackingConfidence) || trackingConfidence is < 0d or > 1d)
            throw new ArgumentOutOfRangeException(nameof(trackingConfidence), "Tracking confidence must be within [0, 1].");
        if (!Enum.IsDefined(trackingState))
            throw new ArgumentOutOfRangeException(nameof(trackingState));

        EffectorId = effectorId;
        TimestampNanoseconds = timestampNanoseconds;
        CoordinateFrame = coordinateFrame;
        PositionMeters = positionMeters;
        TrackingConfidence = trackingConfidence;
        TrackingState = trackingState;
    }

    /// <summary>Semantic identity of the observed hand, tool, or other effector.</summary>
    public string EffectorId { get; }

    /// <summary>Host-converted monotonic timestamp in nanoseconds.</summary>
    public long TimestampNanoseconds { get; }

    /// <summary>Named coordinate frame in which the position is expressed.</summary>
    public string CoordinateFrame { get; }

    /// <summary>Observed position in metres.</summary>
    public Vector3 PositionMeters { get; }

    /// <summary>Host-provided tracking confidence in [0, 1].</summary>
    public double TrackingConfidence { get; }

    /// <summary>Explicit tracking availability; a lost sample is never treated as a valid pose.</summary>
    public GestureTrackingState TrackingState { get; }

    private static bool IsFinite(Vector3 value) =>
        float.IsFinite(value.X) && float.IsFinite(value.Y) && float.IsFinite(value.Z);
}

/// <summary>Availability state supplied by the host for one spatial observation.</summary>
public enum GestureTrackingState
{
    /// <summary>A current tracked observation is available.</summary>
    Tracked,
    /// <summary>The source is temporarily not tracked.</summary>
    NotTracked,
    /// <summary>The source explicitly reports tracking loss.</summary>
    Lost
}
