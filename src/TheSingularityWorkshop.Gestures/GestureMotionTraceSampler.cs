using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// One time sample of a named local transform channel in a Gesture procedure.
/// </summary>
/// <remarks>
/// This is requested local-pose data. It is not a world-space trajectory, a rig hierarchy,
/// or evidence that Physics achieved the requested movement.
/// </remarks>
public sealed record GestureTracePoint(
    double ElapsedSeconds,
    double GestureProgress,
    double TrackProgress,
    PoseTransform LocalTransform);

/// <summary>
/// The sampled trajectory of one stable, provider-named transform channel.
/// </summary>
public sealed class GestureTransformTrack
{
    internal GestureTransformTrack(string transformName, IEnumerable<GestureTracePoint> points)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformName);
        ArgumentNullException.ThrowIfNull(points);
        TransformName = transformName;
        Points = Array.AsReadOnly(points.ToArray());
    }

    /// <summary>Stable transform identity supplied by the target provider.</summary>
    public string TransformName { get; }

    /// <summary>Time-ordered local transform samples for this channel.</summary>
    public IReadOnlyList<GestureTracePoint> Points { get; }
}

/// <summary>
/// A disposable inspection snapshot containing solid evaluated poses and one trajectory per named transform.
/// </summary>
public sealed class GestureMotionTrace
{
    internal GestureMotionTrace(
        IEnumerable<EvaluatedPose> poses,
        IEnumerable<GestureTransformTrack> tracks)
    {
        ArgumentNullException.ThrowIfNull(poses);
        ArgumentNullException.ThrowIfNull(tracks);
        Poses = Array.AsReadOnly(poses.ToArray());
        Tracks = Array.AsReadOnly(tracks.ToArray());
        TracksByTransform = new ReadOnlyDictionary<string, GestureTransformTrack>(
            Tracks.ToDictionary(static track => track.TransformName, StringComparer.Ordinal));
    }

    /// <summary>Solid local-pose snapshots in the same order as the trace samples.</summary>
    public IReadOnlyList<EvaluatedPose> Poses { get; }

    /// <summary>Per-transform trajectories ordered by ordinal transform identity.</summary>
    public IReadOnlyList<GestureTransformTrack> Tracks { get; }

    /// <summary>Read-only lookup of a track by its provider-defined transform identity.</summary>
    public IReadOnlyDictionary<string, GestureTransformTrack> TracksByTransform { get; }
}

/// <summary>
/// Samples the deterministic CPU reference evaluator into pose snapshots and per-transform trajectories.
/// </summary>
/// <remarks>
/// Sampling is caller-driven and bounded. It does not mutate a GestureDefinition or GesturePlayback,
/// resolve parent/child transforms, compose world coordinates, derive force, or claim physical achievement.
/// Renderer/Visualize may use Poses for ghosted solid configurations and Tracks for individual point trails.
/// </remarks>
public static class GestureMotionTraceSampler
{
    /// <summary>Maximum number of samples in one inspection trace.</summary>
    public const int MaximumSampleCount = 4096;

    /// <summary>
    /// Samples the closed elapsed-time interval from zero through durationSeconds, inclusive.
    /// Every pose is evaluated with the same stable identity seed and variation profile.
    /// </summary>
    public static GestureMotionTrace Sample(
        GestureDefinition definition,
        double durationSeconds,
        int sampleCount,
        GestureVariation? variation = null,
        ulong identitySeed = 0)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (!double.IsFinite(durationSeconds) || durationSeconds <= 0d)
            throw new ArgumentOutOfRangeException(nameof(durationSeconds),
                "Duration must be finite and positive.");
        if (sampleCount < 2 || sampleCount > MaximumSampleCount)
            throw new ArgumentOutOfRangeException(nameof(sampleCount),
                $"Sample count must be between 2 and {MaximumSampleCount}.");

        variation ??= GestureVariation.None;
        variation.Validate();

        var poses = new EvaluatedPose[sampleCount];
        var transformNames = new SortedSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < sampleCount; index++)
        {
            var fraction = (double)index / (sampleCount - 1);
            var elapsedSeconds = durationSeconds * fraction;
            var pose = GestureEvaluator.Evaluate(
                definition, elapsedSeconds, durationSeconds, variation, identitySeed);
            poses[index] = pose;
            foreach (var transformName in pose.LocalTransforms.Keys)
                transformNames.Add(transformName);
        }

        var tracks = new List<GestureTransformTrack>(transformNames.Count);
        foreach (var transformName in transformNames)
        {
            var points = new List<GestureTracePoint>(sampleCount);
            for (var index = 0; index < sampleCount; index++)
            {
                var fraction = (double)index / (sampleCount - 1);
                var elapsedSeconds = durationSeconds * fraction;
                var pose = poses[index];
                if (!pose.LocalTransforms.TryGetValue(transformName, out var localTransform) ||
                    !pose.TransformProgress.TryGetValue(transformName, out var trackProgress))
                    continue;

                points.Add(new GestureTracePoint(
                    elapsedSeconds, pose.NormalizedProgress, trackProgress, localTransform));
            }

            tracks.Add(new GestureTransformTrack(transformName, points));
        }

        return new GestureMotionTrace(poses, tracks);
    }
}
