using System.Numerics;

namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic CPU reference evaluator for optimized and future GPU implementations to match.</summary>
public static class GestureEvaluator
{
    /// <summary>Evaluates a Gesture at elapsed time using the legacy stable identity variation hash.</summary>
    /// <remarks>
    /// This overload preserves the original deterministic reference vectors. Hosts
    /// that need a shared keyed random source should use <see cref="EvaluateWithSample"/>.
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
            ToUnitInterval(Mix(identitySeed ^ 0x9E3779B97F4A7C15UL)));
        return EvaluateWithSample(definition, elapsedSeconds, durationSeconds, sample, variation);
    }

    /// <summary>Evaluates a Gesture using deterministic unit samples supplied by the caller.</summary>
    /// <remarks>
    /// Supply samples derived from stable keys such as entity identity, logical tick,
    /// and channel purpose. This keeps random-number generation and scheduling policy
    /// outside the Gestures domain while making evaluation reproducible.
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

        // Build the union directly into the owned result map. Avoid a temporary
        // HashSet and preserve the existing left-then-right transform semantics.
        var transforms = new Dictionary<string, PoseTransform>(
            left.LocalTransforms.Count + right.LocalTransforms.Count,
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

        var lateral = (float)((sample.LateralUnit * 2d - 1d) * variation.MaximumLateralOffset);
        return new EvaluatedPose(progress, progress >= 1d, transforms, new Vector3(lateral, 0f, 0f));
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
