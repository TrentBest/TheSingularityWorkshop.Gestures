using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic CPU reference evaluator for optimized and future GPU implementations to match.</summary>
public static class GestureEvaluator
{
    /// <summary>Evaluates a Gesture at elapsed time using stable identity-derived variation.</summary>
    /// <remarks>
    /// Identity variation is constant for the playback. Global speed/root variation and
    /// each named transform's tempo/phase/amplitude channels are derived from stable identity keys;
    /// they are never re-rolled per frame.
    /// </remarks>
    public static EvaluatedPose Evaluate(
        GestureDefinition definition,
        double elapsedSeconds,
        double durationSeconds,
        GestureVariation? variation = null,
        ulong identitySeed = 0)
    {
        var sample = new GestureVariationSample(
            ToUnitInterval(Mix(identitySeed)),
            ToUnitInterval(Mix(identitySeed ^ 0x9E3779B97F4A7C15UL)),
            identitySeed);
        return EvaluateWithSample(definition, elapsedSeconds, durationSeconds, sample, variation);
    }

    /// <summary>Evaluates a Gesture using deterministic unit samples supplied by the caller.</summary>
    /// <remarks>
    /// Supply samples derived from stable keys such as entity identity, logical tick,
    /// and channel purpose. ChannelSeed remains stable for the playback so each named
    /// transform receives a repeatable tempo/phase/amplitude fingerprint.
    /// </remarks>
    public static EvaluatedPose EvaluateWithSample(
        GestureDefinition definition,
        double elapsedSeconds,
        double durationSeconds,
        GestureVariationSample sample,
        GestureVariation? variation = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        if (!double.IsFinite(elapsedSeconds))
            throw new ArgumentOutOfRangeException(nameof(elapsedSeconds), "Elapsed time must be finite.");
        if (!double.IsFinite(durationSeconds) || durationSeconds <= 0d)
            throw new ArgumentOutOfRangeException(nameof(durationSeconds), "Duration must be finite and positive.");

        sample.Validate();
        variation ??= GestureVariation.None;
        variation.Validate();
        var speed = 1d + ((sample.SpeedUnit * 2d - 1d) * variation.MaximumSpeedDeviation);
        var progress = Math.Clamp(Math.Max(0d, elapsedSeconds) * speed / durationSeconds, 0d, 1d);

        var transforms = new Dictionary<string, PoseTransform>(StringComparer.Ordinal);
        var transformProgress = new Dictionary<string, double>(StringComparer.Ordinal);
        var transformNames = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var keyframe in definition.Keyframes)
            foreach (var name in keyframe.LocalTransforms.Keys)
                transformNames.Add(name);

        foreach (var transformName in transformNames)
        {
            var channel = Mix(sample.ChannelSeed ^ StableHash(transformName));
            var amplitudeUnit = ToUnitInterval(channel);
            var phaseUnit = ToUnitInterval(Mix(channel ^ 0xD1B54A32D192ED03UL));
            var speedUnit = ToUnitInterval(Mix(channel ^ 0x94D049BB133111EBUL));

            GestureTrackVariationRange? trackRange = null;
            if (variation.TrackProfile is { } profile &&
                profile.TryGetRange(transformName, out var configuredRange))
                trackRange = configuredRange;

            var phaseOffset = trackRange is null
                ? 0d
                : trackRange.MinimumProgressOffset +
                  ((trackRange.MaximumProgressOffset - trackRange.MinimumProgressOffset) * phaseUnit);
            var trackSpeed = trackRange is null
                ? 1d
                : trackRange.MinimumSpeedMultiplier +
                  ((trackRange.MaximumSpeedMultiplier - trackRange.MinimumSpeedMultiplier) * speedUnit);
            var trackProgress = Math.Clamp((progress * trackSpeed) + phaseOffset, 0d, 1d);

            if (!TryEvaluateTransform(definition, transformName, trackProgress, out var pose))
                continue;

            var amplitude = trackRange is null
                ? 1f + ((float)(amplitudeUnit * 2d - 1d) * variation.MaximumLocalTranslationAmplitudeDeviation)
                : trackRange.MinimumTranslationAmplitude +
                  ((trackRange.MaximumTranslationAmplitude - trackRange.MinimumTranslationAmplitude) * (float)amplitudeUnit);

            if (amplitude != 1f)
            {
                var origin = FindFirstTransform(definition, transformName);
                var position = origin.Position + ((pose.Position - origin.Position) * amplitude);
                pose = new PoseTransform(position, pose.Rotation, pose.Scale);
            }

            transforms.Add(transformName, pose);
            transformProgress.Add(transformName, trackProgress);
        }

        var lateral = (float)((sample.LateralUnit * 2d - 1d) * variation.MaximumLateralOffset);
        return new EvaluatedPose(progress, progress >= 1d, transforms, transformProgress,
            new Vector3(lateral, 0f, 0f));
    }

    private static bool TryEvaluateTransform(
        GestureDefinition definition,
        string transformName,
        double progress,
        out PoseTransform transform)
    {
        var rightIndex = 1;
        while (rightIndex < definition.Keyframes.Count - 1 &&
               definition.Keyframes[rightIndex].Time < progress)
            rightIndex++;

        var left = definition.Keyframes[rightIndex - 1];
        var right = definition.Keyframes[rightIndex];
        var hasLeft = left.LocalTransforms.TryGetValue(transformName, out var from);
        var hasRight = right.LocalTransforms.TryGetValue(transformName, out var to);

        if (!hasLeft && !hasRight)
        {
            transform = default;
            return false;
        }

        if (!hasLeft)
        {
            transform = to;
            return true;
        }

        if (!hasRight)
        {
            transform = from;
            return true;
        }

        var segmentLength = right.Time - left.Time;
        var amount = segmentLength <= 0d ? 1f : (float)((progress - left.Time) / segmentLength);
        transform = PoseTransform.Interpolate(from, to, amount);
        return true;
    }

    private static PoseTransform FindFirstTransform(GestureDefinition definition, string transformName)
    {
        foreach (var keyframe in definition.Keyframes)
            if (keyframe.LocalTransforms.TryGetValue(transformName, out var transform))
                return transform;

        throw new InvalidOperationException(
            $"Transform '{transformName}' is not present in the Gesture definition.");
    }

    // FNV-1a over UTF-16 code units: stable across processes and runtimes.
    private static ulong StableHash(string value)
    {
        var hash = 14695981039346656037UL;
        foreach (var character in value)
        {
            hash ^= character;
            hash *= 1099511628211UL;
        }
        return hash;
    }

    private static ulong Mix(ulong value)
    {
        value += 0x9E3779B97F4A7C15UL;
        value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
        value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;
        return value ^ (value >> 31);
    }

    private static double ToUnitInterval(ulong value) => (value >> 11) * (1.0 / (1UL << 53));
}
