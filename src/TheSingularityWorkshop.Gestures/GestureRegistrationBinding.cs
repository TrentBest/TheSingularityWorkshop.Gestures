namespace TheSingularityWorkshop.Gestures;

/// <summary>Deterministic result of binding registration requirements to a discovered provider offer.</summary>
public enum GestureRegistrationBindingStatus
{
    Bound,
    ProviderMismatch,
    OfferMismatch,
    StaleVersion,
    TargetKindMismatch,
    RegistrationGestureNotAdvertised
}

/// <summary>
/// Connects discovery metadata to provider-owned registration requirements. This is a metadata
/// contract check only; it does not reserve a target or establish a live registration.
/// </summary>
public sealed class GestureRegistrationBinding
{
    private GestureRegistrationBinding(
        GestureRegistrationBindingStatus status,
        GestureTargetProfile discoveredProfile,
        GestureRegistrationProfile registrationProfile)
    {
        Status = status;
        DiscoveredProfile = discoveredProfile;
        RegistrationProfile = registrationProfile;
    }

    public GestureRegistrationBindingStatus Status { get; }
    public GestureTargetProfile DiscoveredProfile { get; }
    public GestureRegistrationProfile RegistrationProfile { get; }
    public bool IsBound => Status == GestureRegistrationBindingStatus.Bound;

    /// <summary>
    /// Binds only when provider, offer, version, target kind, and advertised registration
    /// Gesture identity agree exactly. Version mismatch is reported separately as stale metadata.
    /// </summary>
    public static GestureRegistrationBinding Evaluate(
        GestureTargetProfile discoveredProfile,
        GestureRegistrationProfile registrationProfile)
    {
        ArgumentNullException.ThrowIfNull(discoveredProfile);
        ArgumentNullException.ThrowIfNull(registrationProfile);

        var status =
            !string.Equals(discoveredProfile.ProviderId, registrationProfile.ProviderId, StringComparison.Ordinal)
                ? GestureRegistrationBindingStatus.ProviderMismatch
            : !string.Equals(discoveredProfile.OfferId, registrationProfile.OfferId, StringComparison.Ordinal)
                ? GestureRegistrationBindingStatus.OfferMismatch
            : !string.Equals(discoveredProfile.Version, registrationProfile.Version, StringComparison.Ordinal)
                ? GestureRegistrationBindingStatus.StaleVersion
            : !string.Equals(discoveredProfile.TargetKind, registrationProfile.TargetKind, StringComparison.Ordinal)
                ? GestureRegistrationBindingStatus.TargetKindMismatch
            : !discoveredProfile.GestureIds.Contains(registrationProfile.RegistrationGestureId, StringComparer.Ordinal)
                ? GestureRegistrationBindingStatus.RegistrationGestureNotAdvertised
            : GestureRegistrationBindingStatus.Bound;

        return new GestureRegistrationBinding(status, discoveredProfile, registrationProfile);
    }
}
