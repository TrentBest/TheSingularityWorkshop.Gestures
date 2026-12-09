using TheSingularityWorkshop.MicroBundleDomain;

namespace TheSingularityWorkshop.Gestures.MicroBundles;

/// <summary>
/// Exposes the deterministic Gesture procedure evaluator through the published,
/// host-neutral MicroBundle runtime contract.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="MicroBundleDescriptor.Id"/> is supplied by the in-process host and is
/// not a portable ontology identity, repository storage handle, or serialized manifest ID.
/// </para>
/// <para>
/// This adapter intentionally uses only MicroBundleDomain 1.0.1's published runtime
/// surface. It does not depend on development-only portable identity or typed-provider
/// contracts, FSM_COS, MicroBundleRepository, a renderer, or a device host.
/// </para>
/// </remarks>
public sealed class GestureProcedureEvaluationMicroBundle : IMicroBundle
{
    /// <summary>
    /// Creates the stateless procedure-evaluation capability with a host-assigned runtime ID.
    /// </summary>
    /// <param name="runtimeId">Non-zero in-process runtime identity assigned by the host.</param>
    /// <param name="version">Exact capability version selected by the host.</param>
    public GestureProcedureEvaluationMicroBundle(ulong runtimeId, string version)
    {
        Descriptor = new MicroBundleDescriptor(runtimeId, version);
    }

    /// <inheritdoc />
    public MicroBundleDescriptor Descriptor { get; }

    /// <inheritdoc />
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies { get; } =
        Array.Empty<MicroBundleDependencyRequest>();

    /// <summary>
    /// The evaluator is stateless and requires no host configuration or installation work.
    /// </summary>
    public void Load(IMicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
    }

    /// <summary>
    /// This capability does not mutate or arbitrate the composition.
    /// </summary>
    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }

    /// <summary>Evaluates a procedure using Gestures' deterministic reference implementation.</summary>
    public EvaluatedPose Evaluate(
        GestureDefinition definition,
        double elapsedSeconds,
        double durationSeconds,
        GestureVariation? variation = null,
        ulong identitySeed = 0) =>
        GestureEvaluator.Evaluate(definition, elapsedSeconds, durationSeconds, variation, identitySeed);

    /// <summary>Evaluates a procedure using deterministic unit samples supplied by the host.</summary>
    public EvaluatedPose EvaluateWithSample(
        GestureDefinition definition,
        double elapsedSeconds,
        double durationSeconds,
        GestureVariationSample sample,
        GestureVariation? variation = null) =>
        GestureEvaluator.EvaluateWithSample(definition, elapsedSeconds, durationSeconds, sample, variation);
}
