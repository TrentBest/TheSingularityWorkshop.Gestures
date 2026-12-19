namespace TheSingularityWorkshop.Gestures;

/// <summary>
/// Provider-owned requirements for registering an actor rig with one concrete target instance.
/// Registration is distinct from the action procedures the actor may perform after registration.
/// </summary>
public sealed class GestureRegistrationProfile
{
    public GestureRegistrationProfile(
        string providerId,
        string offerId,
        string version,
        string targetKind,
        string registrationGestureId,
        IEnumerable<string>? requiredAnchorNames = null,
        IEnumerable<string>? requiredEffectorIds = null)
    {
        ProviderId = Required(providerId, nameof(providerId));
        OfferId = Required(offerId, nameof(offerId));
        Version = Required(version, nameof(version));
        TargetKind = Required(targetKind, nameof(targetKind));
        RegistrationGestureId = Required(registrationGestureId, nameof(registrationGestureId));
        RequiredAnchorNames = Snapshot(requiredAnchorNames, nameof(requiredAnchorNames));
        RequiredEffectorIds = Snapshot(requiredEffectorIds, nameof(requiredEffectorIds));
    }

    public string ProviderId { get; }
    public string OfferId { get; }
    public string Version { get; }
    public string TargetKind { get; }

    /// <summary>
    /// Gesture used to establish the provider's registration pose. It is not an action
    /// procedure and completing its evaluation does not prove physical occupancy or contact.
    /// </summary>
    public string RegistrationGestureId { get; }

    /// <summary>Semantic anchors the actor-side rig adapter must expose for this target.</summary>
    public IReadOnlyList<string> RequiredAnchorNames { get; }

    /// <summary>Semantic effectors the actor-side rig adapter must expose for this target.</summary>
    public IReadOnlyList<string> RequiredEffectorIds { get; }

    private static string Required(string value, string parameterName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Value must not be empty.", parameterName)
            : value;

    private static IReadOnlyList<string> Snapshot(IEnumerable<string>? values, string parameterName)
    {
        var snapshot = (values ?? []).ToArray();
        if (snapshot.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Names must not be empty.", parameterName);
        if (snapshot.Distinct(StringComparer.Ordinal).Count() != snapshot.Length)
            throw new ArgumentException("Names must be unique.", parameterName);
        Array.Sort(snapshot, StringComparer.Ordinal);
        return Array.AsReadOnly(snapshot);
    }
}

/// <summary>Deterministic compatibility result for one actor/target registration attempt.</summary>
public sealed class GestureRegistrationCompatibility
{
    internal GestureRegistrationCompatibility(
        string actorInstanceId,
        string targetInstanceId,
        GestureRegistrationProfile profile,
        IReadOnlyList<string> missingAnchors,
        IReadOnlyList<string> missingEffectors)
    {
        ActorInstanceId = actorInstanceId;
        TargetInstanceId = targetInstanceId;
        Profile = profile;
        MissingAnchorNames = missingAnchors;
        MissingEffectorIds = missingEffectors;
    }

    public string ActorInstanceId { get; }
    public string TargetInstanceId { get; }
    public GestureRegistrationProfile Profile { get; }
    public IReadOnlyList<string> MissingAnchorNames { get; }
    public IReadOnlyList<string> MissingEffectorIds { get; }
    public bool IsCompatible => MissingAnchorNames.Count == 0 && MissingEffectorIds.Count == 0;
}

/// <summary>
/// Evaluates semantic rig compatibility without owning rig topology, registration state,
/// provider execution, reservations, navigation, or physical outcomes.
/// </summary>
public static class GestureRegistrationEvaluator
{
    public static GestureRegistrationCompatibility Evaluate(
        GestureRegistrationProfile profile,
        string actorInstanceId,
        string targetInstanceId,
        IEnumerable<string> availableAnchorNames,
        IEnumerable<string> availableEffectorIds)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(actorInstanceId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetInstanceId);
        ArgumentNullException.ThrowIfNull(availableAnchorNames);
        ArgumentNullException.ThrowIfNull(availableEffectorIds);

        var anchors = ReadNames(availableAnchorNames, nameof(availableAnchorNames));
        var effectors = ReadNames(availableEffectorIds, nameof(availableEffectorIds));
        var missingAnchors = profile.RequiredAnchorNames.Where(name => !anchors.Contains(name)).ToArray();
        var missingEffectors = profile.RequiredEffectorIds.Where(name => !effectors.Contains(name)).ToArray();

        return new GestureRegistrationCompatibility(
            actorInstanceId,
            targetInstanceId,
            profile,
            Array.AsReadOnly(missingAnchors),
            Array.AsReadOnly(missingEffectors));
    }

    private static HashSet<string> ReadNames(IEnumerable<string> values, string parameterName)
    {
        var snapshot = values.ToArray();
        if (snapshot.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("Names must not be empty.", parameterName);
        return new HashSet<string>(snapshot, StringComparer.Ordinal);
    }
}
