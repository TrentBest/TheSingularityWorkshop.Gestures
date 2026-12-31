# Consumer quickstart — source-backed Gestures contracts

This guide is the smallest external-consumer entry point for the public API currently implemented on `development`. It deliberately describes executable contracts rather than future plans.

## Package and target

- Project: `TheSingularityWorkshop.Gestures`
- Target framework: `.NET 10` (`net10.0`)
- Namespace: `TheSingularityWorkshop.Gestures`
- Core dependencies: .NET / `System.Numerics`; no Unity, WPF, Renderer, Visualize, Physics, or FSM_API dependency is required.

Build the repository with the .NET 10 SDK:

```bash
dotnet restore TheSingularityWorkshop.Gestures.slnx
dotnet build TheSingularityWorkshop.Gestures.slnx --configuration Release --no-restore
dotnet test TheSingularityWorkshop.Gestures.slnx --configuration Release --no-build
```

The package is not published by this guide. NuGet publication remains a separately governed maintainer action.

## Executable external-consumer proof

The repository includes [`samples/external-consumer`](../samples/external-consumer/README.md), a standalone .NET 10 console project whose only project reference is the Gestures library. It creates a definition and semantic anchor, advances caller-driven playback, exercises pause/resume/cancel, and samples named transform tracks. The canonical build workflow builds and runs this project on every eligible source push. This proves project-reference consumption of the source project; it does not prove consumption of a published NuGet package.

## 1. Define and evaluate a procedure

A `GestureDefinition` is an immutable, engine-neutral set of normalized `GestureKeyframe` values and optional semantic `GestureAnchor` values. Keyframes must start at 0, end at 1, and increase strictly. Each frame maps stable transform names to `PoseTransform` values.

```csharp
using System.Numerics;
using TheSingularityWorkshop.Gestures;

var gesture = new GestureDefinition(
    "locomotion.walk.reference",
    [
        new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
        {
            ["root"] = PoseTransform.Identity,
            ["left-foot"] = new PoseTransform(
                new Vector3(-0.15f, 0f, 0f), Quaternion.Identity, Vector3.One),
            ["right-foot"] = new PoseTransform(
                new Vector3(0.15f, 0f, 0f), Quaternion.Identity, Vector3.One)
        }),
        new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
        {
            ["root"] = PoseTransform.Identity,
            ["left-foot"] = new PoseTransform(
                new Vector3(0.15f, 0f, 0f), Quaternion.Identity, Vector3.One),
            ["right-foot"] = new PoseTransform(
                new Vector3(-0.15f, 0f, 0f), Quaternion.Identity, Vector3.One)
        })
    ],
    [
        new GestureAnchor("ground-contact", "root", PoseTransform.Identity)
    ]);

var variation = new GestureVariation
{
    MaximumSpeedDeviation = 0.08d,
    MaximumLateralOffset = 0.025f,
    MaximumLocalTranslationAmplitudeDeviation = 0.05f
};

var playback = new GesturePlayback(
    gesture,
    durationSeconds: 1.2d,
    variation: variation,
    identitySeed: 0xC0FFEEUL);

EvaluatedPose initialPose = playback.Start();
EvaluatedPose nextPose = playback.Advance(1d / 60d);

PoseTransform root = nextPose.LocalTransforms["root"];
Vector3 presentationOffset = nextPose.RootOffset;
bool complete = nextPose.IsComplete;
```

The evaluator linearly interpolates translation and scale and uses quaternion spherical interpolation for rotation. Variation is deterministic for the supplied identity seed and bounded by the declared profile. Per-point phase, tempo, and amplitude ranges can be supplied through GestureTrackVariationProfile; each evaluated pose reports its effective progression in TransformProgress. `EvaluatedPose` contains local transform output, global normalized progress, per-transform progression, completion status, and a separate root/presentation offset.

The host supplies time. `GesturePlayback` is a single-use caller-driven coordinator with `Ready`, `Playing`, `Paused`, `Completed`, and `Cancelled` states. It does not run a clock, resolve anchors, blend competing procedures, or decide whether a physical action succeeded.

To inspect the full movement over time, sample the same reference evaluator into solid poses and one trajectory per named transform:

```csharp
GestureMotionTrace trace = GestureMotionTraceSampler.Sample(
    gesture,
    durationSeconds: 1.2d,
    sampleCount: 120,
    variation: variation,
    identitySeed: 0xC0FFEEUL);

IReadOnlyList<EvaluatedPose> ghostPoses = trace.Poses;
IReadOnlyList<GestureTransformTrack> pointTracks = trace.Tracks;
GestureTransformTrack leftFootPath = trace.TracksByTransform["left-foot"];
```

The sampler includes both elapsed-time endpoints, bounds the trace to 4,096 samples, and preserves the exact local transform values from each pose. Track identity is the provider's transform name; Renderer/Visualize assigns colors and renders trails/ghosts. The trace remains local requested motion, not a composed world-space path or Physics-achieved state. See [Gesture Motion Traces](GESTURE_MOTION_TRACES.md).

A target can also give each named point its own bounded phase and amplitude range:

~~~csharp
var trackProfile = new GestureTrackVariationProfile(
[
    new GestureTrackVariationRange(
        "left-foot",
        minimumProgressOffset: -0.025d,
        maximumProgressOffset: 0.025d,
        minimumTranslationAmplitude: 0.94f,
        maximumTranslationAmplitude: 1.06f,
        minimumSpeedMultiplier: 0.97d,
        maximumSpeedMultiplier: 1.03d)
]);

var individualVariation = new GestureVariation
{
    MaximumSpeedDeviation = 0.04d,
    TrackProfile = trackProfile
};
~~~

The phase interval controls how far that point may lead or lag the ideal progression; the speed interval controls how quickly it traverses the procedure; the amplitude interval independently bounds its translation excursion. These samples are stable for the same transform identity and channel seed, not random per frame. `EvaluatedPose.TransformProgress` and `GestureTracePoint.TrackProgress` expose the actual progression used for each point.

For stateless sampling, use `GestureEvaluator.Evaluate(definition, elapsedSeconds, durationSeconds, variation, identitySeed)`. Use `EvaluateWithSample` when the host already owns stable unit samples.

## 2. Discover provider offers and filter actor eligibility

Provider discovery metadata and concrete offers are distinct. `GestureTargetDiscovery.Find` matches provider-declared target profiles by exact target kind and required capability names, then returns stable ordering. Its result index is local to that query result; persist provider/offer/version identity instead.

```csharp
var profiles = new[]
{
    new GestureTargetProfile(
        providerId: "workshop.vehicle.tank",
        offerId: "crew-entry",
        version: "1",
        targetKind: "tracked-vehicle",
        capabilities: ["climb", "vehicle-entry"],
        gestureIds: ["vehicle.enter"])
};

var matches = GestureTargetDiscovery.Find(
    profiles,
    new GestureTargetQuery(
        targetKind: "tracked-vehicle",
        requiredCapabilities: ["vehicle-entry"]));
```

For a concrete `GestureOffer`, `GestureOfferSelector.Evaluate` checks whether all required actor capabilities and semantic anchor names are present. It returns eligible offers and rejected offers with explicit missing requirements.

```csharp
var offer = new GestureOffer(
    gesture,
    requiredActorCapabilities: ["walk"],
    requiredAnchorNames: ["ground-contact"]);

GestureOfferSelection selection = GestureOfferSelector.Evaluate(
    [offer],
    actorCapabilities: ["walk", "climb"],
    availableAnchorNames: ["ground-contact"]);

bool eligible = selection.Eligible.Count == 1;
```

This is eligibility filtering, not actor intent, ranking, authorization, concrete rig registration, anchor-transform resolution, scheduling, or proof of physical reachability.

## 3. Describe a multi-effector action

`GestureActionProcedure` is an immutable, validated definition of ordered phases. A phase names an effector, semantic anchor, normalized availability interval, and opaque host-defined completion-evidence key. Optional synchronization groups declare which phase trigger timestamps the host must compare and the maximum permitted skew in nanoseconds.

```csharp
var action = new GestureActionProcedure(
    id: "mechanism.two-hand-pull",
    version: "1",
    phases:
    [
        new GestureActionPhase(
            "left-grip", 0, "left-hand", "left-handle",
            0.0d, 0.35d, "left-grip-confirmed"),
        new GestureActionPhase(
            "right-grip", 1, "right-hand", "right-handle",
            0.0d, 0.35d, "right-grip-confirmed"),
        new GestureActionPhase(
            "pull", 2, "both-hands", "lever-travel",
            0.35d, 1.0d, "lever-travel-confirmed")
    ],
    synchronizationGroups:
    [
        new GestureActionSynchronizationGroup(
            "two-hand-grip",
            ["left-grip", "right-grip"],
            maximumTriggerSkewNanoseconds: 50_000_000)
    ]);
```

The definition validates phase order/identity, synchronization membership, and timing bounds. It does not capture input, compare live timestamps, authorize the action, advance an execution session, or establish a successful pull. The host owns observations and policy; Physics owns contact, forces, mechanism movement, and physical outcomes.

## Identity, versioning, compatibility, and rejection

- `GestureDefinition.Id` is a stable semantic identifier supplied by the author; the definition itself has no intrinsic version field. Do not treat an ID as a content hash or assume two definitions with the same ID are interchangeable.
- Provider discovery records (`GestureTargetProfile`) carry an explicit provider/offer `Version` string. Persist the provider ID, offer ID, and version together when a consumer needs to identify a selected offer. The discovery result index is query-local and is not a durable identity.
- The current library project declares package version `0.1.0-alpha.1`. The sample and CI proof use a project reference, not a published package. No NuGet publication, cross-version negotiation, automatic migration, or serialized Gesture wire-format compatibility is implied.
- The current lifecycle documentation does not promise bit-identical floating-point results across every runtime/CPU architecture, and no versioned serialized Gesture data format is defined yet. Consumers needing persistence across revisions must own an explicit versioned envelope and migration policy until that separate contract exists.
- Invalid definitions, malformed transforms, invalid durations, and invalid time deltas fail through argument exceptions. Illegal playback state transitions fail with `InvalidOperationException`. Offer selection reports missing actor capabilities and semantic anchors as rejected offers with explicit reasons rather than silently selecting an incompatible offer.
- Unsupported operations are intentionally not synthesized: playback does not provide looping, reverse playback, blending, branching, live input capture, or physical-outcome verification. The host must choose a supported path or implement its own separately owned policy.

## Ownership and non-guarantees

| Concern | Owner |
| --- | --- |
| Reusable procedure definitions, deterministic reference evaluation, bounded identity variation, offer eligibility, action-phase definitions | Gestures |
| Input devices, coordinate/time conversion, actor intent, authorization, anchor-to-instance mapping, scheduling and evidence collection | Host / consumer |
| Forces, collisions, contact, support, achieved movement and physical success | Physics |
| Lifecycle supervision when required by the application | Consumer / FSM_API |
| Observer-relative fidelity and representation | Renderer |
| GPU-facing scene manifestation | Visualize |
| Scene canon, characters, beats and visitor route | StoryBuilder |

The current base evaluator returns independently named local transforms. It does not automatically compose a 3D hierarchy, retarget arbitrary rigs, solve general 3D IK, run a crowd solver, execute a GPU path, or simulate physical contact. Separate planar/stateful IK work is research/prototype scope and must not be mistaken for a general articulated runtime.

## Related source-backed contracts

- [Data model](DATA_MODEL.md)
- [Gesture evaluation lifecycle](GESTURE_EVALUATION_LIFECYCLE.md)
- [Provider-offer selection](GESTURE_OFFER_SELECTION.md)
- [Non-humanoid discovery and batch registration](NON_HUMANOID_GESTURE_DISCOVERY_AND_BATCH_REGISTRATION.md)
- [Provider-driven capability acquisition and crewing](PROVIDER_DRIVEN_CAPABILITY_ACQUISITION_AND_CREWING.md)
- [Domain completion criteria](DOMAIN_COMPLETION_CRITERIA.md)
- [Immersive Motion Studio experience contract](IMMERSIVE_MOTION_STUDIO.md)

When source and documentation disagree, the implementation and its tests are authoritative; update this guide and the domain map together rather than expanding the claim.
