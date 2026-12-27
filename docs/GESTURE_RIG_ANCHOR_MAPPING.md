# Gesture anchors mapped into articulated rigs

Gesture definitions may declare semantic anchors such as a hand grip, paw contact, foot plant, tool tip, or vehicle attachment. An anchor's `ParentJoint` is a provider-authored semantic reference; it is not a universal skeleton name and is not automatically interchangeable with a rig part identity.

`GestureRigAnchorResolver` closes the mapping seam without introducing a canonical anatomy:

1. The target provider supplies an `ArticulatedRigDefinition` and resolves it with `ArticulatedRigPoseResolver`.
2. The provider supplies explicit `GestureRigAnchorBinding` entries from each Gesture anchor name to a part ID in that resolved rig.
3. The resolver composes each anchor's local transform with its mapped part's world transform, returning an immutable `ResolvedGestureAnchorSet`.

The binding is intentionally explicit. A quadruped may map a paw contact to a hindlimb endpoint; a mechanism may map a tool-tip anchor to a carriage; a humanoid may map a hand grip to a hand part. Gestures does not infer those choices.

## Guarantees and limits

- Every declared anchor must have exactly one mapping.
- A mapping must reference a declared anchor and an existing resolved rig part.
- Multiple semantic anchors may map to the same part when their local offsets differ.
- Results preserve Gesture anchor declaration order and carry the source rig identity.
- Resolution is deterministic kinematic composition only. It does not test collision, contact, reachability, balance, or physical success.
- Physics remains authoritative for contact and achieved state; consumers decide how the resolved anchor snapshot is used.

The resolver is additive to the existing transform-track mapping in `GestureRigPoseEvaluator`. It does not change that evaluator's contract or impose a universal skeleton, part vocabulary, coordinate convention, or renderer.
