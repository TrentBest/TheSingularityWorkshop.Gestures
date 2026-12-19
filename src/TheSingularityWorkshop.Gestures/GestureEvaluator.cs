using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic CPU reference evaluator for optimized and future GPU implementations to match.</summary>
public static class GestureEvaluator
{
    /// <summary>Evaluates a Gesture at elapsed time using stable identity-derived variation.</summary>
    /// <remarks>
    /// Identity variation is constant for the playback: speed, root offset, and each
    /// named transform's translation amplitude are derived from stable identity keys.
    /// It must not be re-rolled per frame.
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
    /// and channel purpose. ChannelSeed should remain stable for the playback so each
    /// named transform receives a repeatable amplitude fingerprint.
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

        var rightIndex = 1;
        while (rightIndex < definition.Keyframes.Count - 1 && definition.Keyframes[rightIndex].Time < progress)
            rightIndex++;
        var left = definition.Keyframes[rightIndex - 1];
        var right = definition.Keyframes[rightIndex];
        var segmentLength = right.Time - left.Time;
        var amount = segmentLength <= 0d ? 1f : (float)((progress - left.Time) / segmentLength);

        var transforms = new Dictionary<string, PoseTransform>(
            left.LocalTransforms.Count,
            StringComparer.Ordinal);
        foreach (var pair in left.LocalTransforms)
        {
            var to = right.LocalTransforms.TryGetValue(pair.Key, out var toPose)
                ? toPose
                : pair.Value;
            transforms.Add(pair.Key, PoseTransform.Interpolate(pair.Value, to, amount));
        }

        foreach (var pair in right.LocalTransforms)
        {
            if (left.LocalTransforms.ContainsKey(pair.Key))
                continue;

            transforms.Add(
                pair.Key,
                PoseTransform.Interpolate(pair.Value, pair.Value, amount));
        }

        if (variation.MaximumLocalTranslationAmplitudeDeviation > 0f)
            ApplyTranslationAmplitudeVariation(definition, transforms, sample.ChannelSeed,
                variation.MaximumLocalTranslationAmplitudeDeviation);

        var lateral = (float)((sample.LateralUnit * 2d - 1d) * variation.MaximumLateralOffset);
        return new EvaluatedPose(progress, progress >= 1d, transforms, new Vector3(lateral, 0f, 0f));
    }

    private static void ApplyTranslationAmplitudeVariation(
        GestureDefinition definition,
        Dictionary<string, PoseTransform> transforms,
        ulong channelSeed,
        float maximumDeviation)
    {
        foreach (var pair in transforms.ToArray())
        {
            PoseTransform? baseline = null;
            foreach (var frame in definition.Keyframes)
            {
                if (!frame.LocalTransforms.TryGetValue(pair.Key, out var first))
                    continue;
                baseline = first;
                break;
            }

            if (baseline is not { } origin)
                continue;

            var channel = Mix(channelSeed ^ StableHash(pair.Key));
            var unit = ToUnitInterval(channel);
            var amplitude = (float)(1d + ((unit * 2d - 1d) * maximumDeviation));
            var pose = pair.Value;
            var position = origin.Position + ((pose.Position - origin.Position) * amplitude);
            transforms[pair.Key] = new PoseTransform(position, pose.Rotation, pose.Scale);
        }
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
