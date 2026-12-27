# Gesture anchors mapped into articulated rigs

Gesture definitions may declare semantic anchors such as a hand grip, paw contact, foot plant, tool tip, or vehicle attachment. An anchor's `ParentJoint` is a provider-authored semantic reference; it is not a universal skeleton name and is not automatically interchangeable with a rig part identity.

`GestureRigAnchorResolver` closes the mapping seam without introducing a canonical anatomy:

1. The target provider supplies an `ArticulatedRigDefinition` and resolves it with `ArticulatedRigPoseResolver`.
2. The provider supplies explicit `GestureRigAnchorBinding` entries from each Gesture anchor name to a part ID in that resolved rig.
3. The resolver composes each anchor's local transform with its mapped part's world transform, returning an immutable `ResolvedGestureAnchorSet`.

The binding is intentionally explicit. A quadruped may map a paw contact to a hindlimb endpoint; a mechanism may map a tool-tip anchor to a carriage; a humanoid may map a hand grip to a hand part. Gestures does not infer those choices.


## Resolving anchors from an evaluated Gesture

When a consumer already has an `EvaluatedGestureRigPose`, use the identity-checking overload rather than separately passing a raw anchor list and rig snapshot:

```csharp
var evaluated = GestureRigPoseEvaluator.Evaluate(
    gesture,
    rigId: "performer.rig",
    rigToWorld: PoseTransform.Identity,
    bindings: rigPartBindings,
    elapsedSeconds: elapsedSeconds,
    durationSeconds: durationSeconds);

var anchors = GestureRigAnchorResolver.Resolve(
    gesture,
    evaluated,
    [
        new GestureRigAnchorBinding("wall.contact-left", "performer.left-hand"),
        new GestureRigAnchorBinding("wall.contact-right", "performer.right-hand")
    ]);
```

The overload rejects a Gesture definition whose ID does not match the evaluated rig pose. It then resolves the definition's own declared anchors against that exact rig snapshot. The returned `ResolvedGestureAnchorSet` retains both the rig ID and Gesture ID, so downstream consumers do not have to carry identity in a parallel variable. The lower-level overload for an arbitrary anchor collection leaves `GestureId` null because no owning definition was supplied. Track-to-part bindings and semantic-anchor-to-part bindings remain separate explicit decisions: a host may map an animated hand track to a rig part, then map one or more semantic contacts onto that same part with distinct local offsets.

## Guarantees and limits

- Every declared anchor must have exactly one mapping.
- A mapping must reference a declared anchor and an existing resolved rig part.
- Multiple semantic anchors may map to the same part when their local offsets differ.
- Results preserve Gesture anchor declaration order and carry the source rig identity; the evaluated-Gesture overload also retains the Gesture identity.
- Resolution is deterministic kinematic composition only. It does not test collision, contact, reachability, balance, or physical success.
- Physics remains authoritative for contact and achieved state; consumers decide how the resolved anchor snapshot is used.

The resolver is additive to the existing transform-track mapping in `GestureRigPoseEvaluator`. It does not change that evaluator's contract or impose a universal skeleton, part vocabulary, coordinate convention, or renderer.
