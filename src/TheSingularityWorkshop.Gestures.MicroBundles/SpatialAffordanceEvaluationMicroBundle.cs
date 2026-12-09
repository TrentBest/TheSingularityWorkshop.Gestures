using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.Gestures.MicroBundles;

/// <summary>
/// Exposes the deterministic, host-neutral spatial affordance evaluator as a MicroBundle capability.
/// </summary>
/// <remarks>
/// The runtime ID is assigned by the in-process host and is not a portable ontology identity,
/// repository storage handle, or serialized manifest value. The adapter uses only the published
/// MicroBundleDomain 1.0.1 runtime contract and has no MyVR, Physics, FSM_COS, or presentation dependency.
/// </remarks>
public sealed class SpatialAffordanceEvaluationMicroBundle : IMicroBundle
{
    /// <summary>Creates the stateless spatial-affordance capability with a host-assigned runtime ID.</summary>
    public SpatialAffordanceEvaluationMicroBundle(ulong runtimeId, string version) =>
        Descriptor = new MicroBundleDescriptor(runtimeId, version);

    /// <inheritdoc />
    public MicroBundleDescriptor Descriptor { get; }

    /// <inheritdoc />
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        Array.Empty<MicroBundleDependencyRequest>();

    /// <summary>The evaluator is stateless and requires no host configuration or installation work.</summary>
    public void Load(IMicroBundleLoadContext context) =>
        ArgumentNullException.ThrowIfNull(context);

    /// <summary>This capability does not mutate or arbitrate the composition.</summary>
    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }

    /// <summary>Evaluates one host observation against a declared target and acceptance envelope.</summary>
    public SpatialAffordanceEvaluation Evaluate(
        SpatialAffordanceDefinition definition,
        GestureSpatialObservation observation,
        long evaluatedAtNanoseconds) =>
        SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds);
}
