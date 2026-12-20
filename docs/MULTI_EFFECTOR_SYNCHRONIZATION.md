# Multi-effector synchronization evaluation

**Status:** implemented on `development` as a deterministic CPU evaluator with unit coverage. This is a reusable Gestures capability, not live input acquisition or proof of physical contact.

## Contract

A consumer defines ordered `GestureActionPhase` values and a `GestureActionSynchronizationGroup` on a `GestureActionProcedure`. The procedure's stable `Id` and `Version` are copied into every evaluation result, alongside the group identity, so a consumer can correlate a result to the exact procedure contract it supplied. The host then supplies:

- one `SpatialAffordanceDefinition` for each grouped phase;
- one `GestureSpatialObservation` per phase, already normalized to a common monotonic nanosecond time basis;
- an evaluation timestamp in that same time basis.

`GestureActionSynchronizationEvaluator.Evaluate` evaluates each affordance independently through the existing `SpatialAffordanceEvaluator`, preserves each phase status, then applies the group's shared-frame and maximum-skew requirements.

```csharp
var result = GestureActionSynchronizationEvaluator.Evaluate(
    procedure,
    synchronizationGroupId: "both-hands",
    affordancesByPhaseId: new Dictionary<string, SpatialAffordanceDefinition>
    {
        ["left-grip"] = leftHandAffordance,
        ["right-grip"] = rightHandAffordance
    },
    observationsByPhaseId: new Dictionary<string, GestureSpatialObservation>
    {
        ["left-grip"] = leftHandObservation,
        ["right-grip"] = rightHandObservation
    },
    evaluatedAtNanoseconds: hostMonotonicNow);

if (result.Status == GestureActionSynchronizationStatus.Accepted)
{
    // The consumer may now apply its own action/Experience policy.
}
```

## Aggregate outcomes

| Outcome | Meaning |
|---|---|
| `Accepted` | Every grouped affordance is accepted, all definitions share one named coordinate frame, and observation timestamp skew is within the group's limit. |
| `Rejected` | At least one affordance is rejected (for example outside target, too-low confidence, expired, future-dated) or the timestamp skew exceeds the declared limit. |
| `Interrupted` | Tracking is missing/lost, an observation is stale, a member observation mismatches its declared frame, or the affordance definitions do not share one common frame. |

The result retains its procedure ID/version, group ID, each phase's own `SpatialAffordanceStatus`, and optional observation timestamp in the group's declared member order. If a required observation is missing, that phase is reported as `TrackingUnavailable` with no timestamp. If definitions use different frames, individually accepted phase results remain visible but the aggregate is interrupted and `CoordinateFrame` is null.

The result is a deterministic evaluation snapshot, not a globally unique evaluation ID or a durable replay record. A consumer that needs replay/audit identity must retain the procedure version, affordance definitions, observations, and evaluation timestamp as its own evidence envelope; no persistence or evidence-vault behavior is implied here.

## Ownership and limits

- The host owns device acquisition, calibration, timestamp conversion, and coordinate transforms. Gestures compares only host-normalized observations; it does not reconcile unrelated device clocks or transform frames.
- Gestures reports affordance and synchronization outcomes. It does not infer contact, authorize actions, or simulate achieved movement.
- Physics remains authoritative for contact, forces, mechanism motion, and physical outcomes.
- Experiences remains authoritative for combining action/phase outcomes into spell progress, strain, burnout, and progression.
- MyVR remains the owner of device/session input and avatar mapping. Renderer/Visualize consume presentation data; they do not become authoritative evaluators.

The implementation deliberately leaves procedure execution sessions, host intent, authorization, and Experience-specific consequences outside this reusable capability.
