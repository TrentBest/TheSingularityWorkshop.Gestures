# Spatial Affordance Evaluation

> **Status: implemented deterministic CPU contract with unit and composition tests; exact-head CI is pending.** This is a host-neutral acceptance evaluator, not live device tracking, coordinate conversion, ghost rendering, physical contact, or multi-effector synchronization.

## Purpose

A spatial affordance describes where a semantic effector should be, in which named frame, during which monotonic opportunity window, and under what observation-quality limits. The host supplies the observation; Gestures deterministically evaluates it.

The first implementation deliberately keeps the input boundary small:

- semantic effector identity;
- monotonic timestamp in nanoseconds;
- named coordinate frame;
- position in metres;
- tracking confidence and explicit tracked / not-tracked / lost state.

The host must convert its device clock and pose into this contract before evaluation. Gestures does not acquire hardware data or transform between coordinate frames.

## Contract

### Definition

`SpatialAffordanceDefinition` declares:

- stable affordance ID and required effector ID;
- required coordinate-frame name;
- a `SpatialTargetRegion` (sphere or axis-aligned box);
- uniform spatial tolerance in metres;
- minimum tracking confidence in [0, 1];
- inclusive availability start and exclusive expiry timestamps;
- maximum observation age in nanoseconds.

A sphere is expanded by the declared tolerance in every radial direction. An axis-aligned box is expanded equally along each axis. Comparisons use double-precision intermediate arithmetic to avoid float overflow in boundary calculations.

### Observation

`GestureSpatialObservation` is immutable and validates finite position components, confidence in [0, 1], non-negative timestamp, non-empty identities/frame, and a defined tracking state.

Tracking loss is explicit. A `NotTracked` or `Lost` observation can never be accepted merely because its last known position lies inside the target.

### Evaluation order

`SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds)` applies these fail-closed checks in order:

1. Required effector identity matches.
2. Coordinate-frame names match exactly (ordinal comparison).
3. Tracking state is `Tracked`.
4. Confidence meets the declared minimum.
5. Observation timestamp is not in the future.
6. Observation age does not exceed the declared maximum.
7. The affordance is available (start inclusive, expiry exclusive).
8. Position lies within the target region plus tolerance.

The result is a `SpatialAffordanceEvaluation` with a stable status enum and `IsAccepted`. The same immutable definition, observation, and evaluation timestamp produce the same result.

## Status outcomes

| Status | Meaning |
|---|---|
| `Accepted` | Every identity, tracking, time, and spatial requirement passed |
| `EffectorMismatch` | Observation is for another semantic effector |
| `CoordinateFrameMismatch` | Host has not supplied the target's declared frame |
| `TrackingUnavailable` | Source is not tracked or tracking was lost |
| `TrackingConfidenceTooLow` | Host confidence is below the declared minimum |
| `ObservationFromFuture` | Observation timestamp exceeds evaluation timestamp |
| `ObservationStale` | Observation age exceeds the declared maximum |
| `NotYetAvailable` | Availability start has not been reached |
| `Expired` | Exclusive expiry timestamp has been reached |
| `OutsideTarget` | Position lies outside target plus tolerance |

Invalid definition/observation construction and a negative evaluation timestamp throw argument exceptions rather than silently creating an accepted result.

## MicroBundle boundary

Two independent adapters now exist in `TheSingularityWorkshop.Gestures.MicroBundles`:

- `GestureProcedureEvaluationMicroBundle` exposes deterministic pose evaluation.
- `SpatialAffordanceEvaluationMicroBundle` exposes the spatial acceptance evaluator.

Both implement the published MicroBundleDomain 1.0.1 runtime interface, have host-assigned numeric in-process identities, no declared dependencies, no load-time side effects, and no arbitration changes. A separate integration test composes both roots through FSM_COS 0.1.0-alpha.6 using an in-memory catalog and inspects their behavior from the returned `RuntimeAssembly`.

This is proof of the published numeric compatibility path only. It is not a portable ontology manifest, a digest-verified artifact retrieval path, or source-only typed-provider resolution. Neither adapter project is packed for publication.

## Ownership and limits

- **Gestures:** semantic effector/target requirements, tolerance, timing, and deterministic acceptance result.
- **MyVR / host:** device acquisition, tracking confidence, monotonic clock conversion, coordinate transforms, and avatar mapping.
- **Experience:** which affordance is active, difficulty/skill policy, action unlocks, and gameplay consequences.
- **Physics:** achieved movement, contact, obstruction, constraints, and physical success.
- **Renderer / Visualize:** ghost geometry, color/opacity, accessibility cues, particles, and other presentation.

Not implemented in this first slice: orientation or velocity constraints, coordinate-frame transforms, multi-effector synchronization, phase graphs, guidance decay curves, tracking acquisition, ghost rendering, IK/retargeting, or physical success inference.

## Verification

The unit tests cover sphere and box regions, tolerance, exact box boundaries, effector/frame mismatch, tracking loss, low confidence, stale/future observations, availability/expiry, deterministic replay, and invalid values. The composition test exercises both MicroBundle adapters through FSM_COS.

Check the repository's current development Actions run before treating the latest source as green. The Pages source links this contract and the composition proof; deployment remains separately gated.
