using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Bounded per-identity tempo, phase, and translation-amplitude variation for one provider-named motion track.
/// </summary>
public sealed record GestureTrackVariationRange
{
    public GestureTrackVariationRange(
        string transformName,
        double minimumProgressOffset = 0d,
        double maximumProgressOffset = 0d,
        float minimumTranslationAmplitude = 1f,
        float maximumTranslationAmplitude = 1f,
        double minimumSpeedMultiplier = 1d,
        double maximumSpeedMultiplier = 1d)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transformName);
        if (!double.IsFinite(minimumProgressOffset) || minimumProgressOffset is < -1d or > 1d)
            throw new ArgumentOutOfRangeException(nameof(minimumProgressOffset));
        if (!double.IsFinite(maximumProgressOffset) ||
            maximumProgressOffset is < -1d or > 1d ||
            maximumProgressOffset < minimumProgressOffset)
            throw new ArgumentOutOfRangeException(nameof(maximumProgressOffset));
        if (!float.IsFinite(minimumTranslationAmplitude) || minimumTranslationAmplitude < 0f)
            throw new ArgumentOutOfRangeException(nameof(minimumTranslationAmplitude));
        if (!float.IsFinite(maximumTranslationAmplitude) ||
            maximumTranslationAmplitude < minimumTranslationAmplitude)
            throw new ArgumentOutOfRangeException(nameof(maximumTranslationAmplitude));
        if (!double.IsFinite(minimumSpeedMultiplier) || minimumSpeedMultiplier <= 0d)
            throw new ArgumentOutOfRangeException(nameof(minimumSpeedMultiplier));
        if (!double.IsFinite(maximumSpeedMultiplier) ||
            maximumSpeedMultiplier < minimumSpeedMultiplier)
            throw new ArgumentOutOfRangeException(nameof(maximumSpeedMultiplier));

        TransformName = transformName;
        MinimumProgressOffset = minimumProgressOffset;
        MaximumProgressOffset = maximumProgressOffset;
        MinimumTranslationAmplitude = minimumTranslationAmplitude;
        MaximumTranslationAmplitude = maximumTranslationAmplitude;
        MinimumSpeedMultiplier = minimumSpeedMultiplier;
        MaximumSpeedMultiplier = maximumSpeedMultiplier;
    }

    /// <summary>Provider-defined transform identity to which this range applies.</summary>
    public string TransformName { get; }

    /// <summary>Minimum normalized phase/progression offset for this track.</summary>
    public double MinimumProgressOffset { get; }

    /// <summary>Maximum normalized phase/progression offset for this track.</summary>
    public double MaximumProgressOffset { get; }

    /// <summary>Minimum multiplier applied to the track's authored translation excursion.</summary>
    public float MinimumTranslationAmplitude { get; }

    /// <summary>Maximum multiplier applied to the track's authored translation excursion.</summary>
    public float MaximumTranslationAmplitude { get; }

    /// <summary>Minimum rate multiplier applied to this track's normalized progression.</summary>
    public double MinimumSpeedMultiplier { get; }

    /// <summary>Maximum rate multiplier applied to this track's normalized progression.</summary>
    public double MaximumSpeedMultiplier { get; }
}

/// <summary>
/// Immutable lookup of per-track variation ranges. Unspecified tracks use GestureVariation's global defaults.
/// </summary>
public sealed class GestureTrackVariationProfile
{
    private readonly IReadOnlyDictionary<string, GestureTrackVariationRange> _ranges;

    public GestureTrackVariationProfile(IEnumerable<GestureTrackVariationRange> ranges)
    {
        ArgumentNullException.ThrowIfNull(ranges);
        var copy = new Dictionary<string, GestureTrackVariationRange>(StringComparer.Ordinal);
        foreach (var range in ranges)
        {
            ArgumentNullException.ThrowIfNull(range);
            if (!copy.TryAdd(range.TransformName, range))
                throw new ArgumentException(
                    $"Duplicate variation range for transform '{range.TransformName}'.", nameof(ranges));
        }

        _ranges = new ReadOnlyDictionary<string, GestureTrackVariationRange>(copy);
    }

    /// <summary>All explicitly configured transform ranges.</summary>
    public IReadOnlyDictionary<string, GestureTrackVariationRange> Ranges => _ranges;

    /// <summary>Attempts to resolve the explicit range for a transform.</summary>
    public bool TryGetRange(string transformName, out GestureTrackVariationRange range) =>
        _ranges.TryGetValue(transformName, out range!);
}
