namespace TheSingularityWorkshop.Gestures;

/// <summary>Bounds for deterministic per-identity variation around an ideal Gesture.</summary>
public sealed record GestureVariation
{
    /// <summary>Maximum fractional speed deviation. Must be in [0, 1).</summary>
    public double MaximumSpeedDeviation { get; init; }
    /// <summary>Maximum absolute local X offset returned as a root/presentation offset.</summary>
    public float MaximumLateralOffset { get; init; }
    /// <summary>
    /// Maximum fractional variation in each named transform's authored translation excursion.
    /// A value of 0.08 permits each channel to move between 92% and 108% of its ideal
    /// displacement from that channel's first authored pose.
    /// </summary>
    public float MaximumLocalTranslationAmplitudeDeviation { get; init; }

    /// <summary>
    /// Optional per-transform phase and translation-amplitude ranges. A configured track
    /// overrides the global translation-amplitude deviation for that transform.
    /// </summary>
    public GestureTrackVariationProfile? TrackProfile { get; init; }

    /// <summary>Validates bounds before evaluation.</summary>
    public void Validate()
    {
        if (!double.IsFinite(MaximumSpeedDeviation) || MaximumSpeedDeviation < 0d || MaximumSpeedDeviation >= 1d)
            throw new ArgumentOutOfRangeException(nameof(MaximumSpeedDeviation), "Speed deviation must be in [0, 1).");
        if (!float.IsFinite(MaximumLateralOffset) || MaximumLateralOffset < 0f)
            throw new ArgumentOutOfRangeException(nameof(MaximumLateralOffset), "Lateral offset must be finite and non-negative.");
        if (!float.IsFinite(MaximumLocalTranslationAmplitudeDeviation) ||
            MaximumLocalTranslationAmplitudeDeviation < 0f ||
            MaximumLocalTranslationAmplitudeDeviation >= 1f)
            throw new ArgumentOutOfRangeException(nameof(MaximumLocalTranslationAmplitudeDeviation),
                "Local translation amplitude deviation must be finite and in [0, 1).");
    }

    /// <summary>No individual variation.</summary>
    public static GestureVariation None { get; } = new();
}
