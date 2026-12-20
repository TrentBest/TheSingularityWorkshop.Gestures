# Articulated rig pose resolution

**Status: implemented CPU reference contract with focused tests.** This is a deterministic kinematic transform resolver, not a general skeletal animation, IK, physics, or rendering system.

## Contract

A consumer supplies an `ArticulatedRigDefinition` containing:

- a stable caller-owned rig identity;
- an optional explicit root-part identity (otherwise the unique parentless node is selected);
- a root-local-to-world `PoseTransform`;
- one or more caller-identified parts, each with an optional parent identity and a parent-relative local `PoseTransform`.

No humanoid, quadruped, vehicle, or mechanism bone vocabulary is imposed. The same contract can describe any rooted articulated hierarchy.

The resolver returns an immutable `ResolvedArticulatedRigPose` with the rig identity, selected root identity, original root/world anchor, and one `ResolvedArticulatedRigNode` per input part. Each output node retains its caller-supplied part and parent identities and original local transform, plus the resolved `Matrix4x4` world transform.

## Transform convention

The implementation uses `System.Numerics` row-vector matrix composition:

```text
local = Scale(localScale) * Rotation(localRotation) * Translation(localPosition)
world(root) = local(root) * rigWorldAnchor
world(child) = local(child) * world(parent)
```

The rig/world anchor maps the rig reference frame into world coordinates. The root part's local transform maps root-part coordinates into that rig frame. Every child transform maps that child's local coordinates into its parent's local coordinates. The resolver does not apply the anchor twice and does not infer an authoritative entity/world position.

Output is parent-before-child. Among currently resolvable siblings, ordinal part identity determines stable order, so input enumeration order cannot change the snapshot ordering or computed matrices.

## Validation and failure behavior

The resolver rejects:

- empty rig, part, parent, or explicit root identities;
- null part entries and duplicate part identities;
- zero or multiple parentless roots;
- an explicit root identity that does not match the unique parentless part;
- missing parent references;
- cycles or parts disconnected from the root;
- non-finite input transforms and non-finite composed world matrices.

The input definitions and output node collection are defensively copied/read-only. The resolver is deterministic for identical definitions and does not mutate them.

## Ownership boundary

- **Gestures:** caller-supplied rig/part identities, parent-relative local transforms, root anchor, and deterministic kinematic composition.
- **Renderer:** maps resolved part identities plus caller-owned scene/resource metadata into its render-frame contract; preserves source and observer provenance; does not apply another local transform.
- **Visualize:** validates and manifests Renderer frames through its existing CPU/WebGPU/native providers.
- **Physics:** owns collision, contact, forces, constraints, achieved motion, and physical outcomes.
- **StoryBuilder:** owns canonical scene, beat, and route identity.

The snapshot contains no geometry, material/resource IDs, camera/view/projection, GPU buffers, collision state, force, or achievement evidence.

## Verification

`ArticulatedRigPoseResolverTests` covers nested composition under rotated/scaled parents, input-order-independent output, duplicate and missing identities, multiple roots, mismatched explicit root identity, disconnected cycles, null entries, and non-finite composed transforms.

Run:

```bash
dotnet test tests/TheSingularityWorkshop.Gestures.Tests/TheSingularityWorkshop.Gestures.Tests.csproj --configuration Release
```

This CPU contract is the source-side input for [Renderer issue #44](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/44), coordinated with [Gestures issue #52](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/52). No Renderer dependency is added to Gestures.


## Gesture evaluation into a rig

`GestureRigPoseEvaluator` is the explicit bridge from the deterministic Gesture evaluator to the articulated-rig snapshot. A `GestureRigPartBinding` maps one named Gesture transform track to one caller-owned part identity and parent identity, with a rest transform for parts not animated by that Gesture.

`GestureRigPoseEvaluator.Evaluate` evaluates the supplied `GestureDefinition` and resolves the bound parts through the same `ArticulatedRigPoseResolver`. `GestureRigPoseEvaluator.Resolve` also accepts an existing `EvaluatedPose`, allowing a host to preserve its own evaluation cadence and deterministic variation sample.

The bridge fails closed when an evaluated track has no binding, a track or part is bound more than once, or the supplied part topology is invalid. Bindings not animated by the current Gesture retain their declared rest transforms. The caller supplies the rig identity, root/world anchor, and optional root-part identity; Gestures does not synthesize them.

`EvaluatedGestureRigPose` preserves both outputs: the original Gesture evaluation (including normalized progress, completion, per-track progress, and root projection offset) and the resolved articulated rig snapshot. The Gesture root offset remains separate presentation/root-projection data and is not silently applied to the rig/world anchor.

`GestureRigPoseEvaluatorTests` covers named-track mapping, nested world composition, rest-pose fallback, unbound tracks, duplicate bindings, missing parents, and the separation between root projection offset and the rig/world anchor. This bridge remains CPU-only and does not introduce a Renderer or Visualize dependency.
