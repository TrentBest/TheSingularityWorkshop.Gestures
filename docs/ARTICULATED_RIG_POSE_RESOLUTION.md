# Articulated Rig Pose Resolution

## Purpose

Gestures provides a deterministic, engine-neutral conversion from caller-authored parent-relative part transforms to resolved world transforms. This is the first narrow rig-hierarchy handoff seam for Renderer consumers.

## Contract

- The consumer supplies the rig ID and every part ID. Gestures does not mint StoryBuilder scene, beat, route, or Experience identities.
- Each part has one optional parent ID and a local PoseTransform.
- The rig supplies a world transform for its unique root.
- Resolution composes local transforms with parent world transforms using System.Numerics row-vector order (local * parentWorld).
- Results retain local transforms and parent IDs alongside resolved world matrices.
- Output is deterministic and parent-before-child; sibling traversal is ordinal by caller-supplied part ID, independent of input enumeration order.
- Duplicate IDs, missing parents, multiple roots, cycles, and non-finite resolved transforms are rejected.

## Ownership boundary

This snapshot is kinematic pose data only. It contains no geometry or material resources, observer/camera matrices, Renderer representation/focus decisions, GPU resources, collision results, forces, or physically achieved state.

Renderer owns the observer-aware adapter that combines this pose with its frame policy. Visualize owns scene manifestation and backend execution. Physics owns physical outcomes. StoryBuilder owns canonical authored scene/beat/route identity.

The existing StatefulJointNode and StatefulPlanarArmature remain planar reference models; this resolver does not claim to be a universal skeleton schema, animation retargeter, skinning system, or full character rig.

## Verification

ArticulatedRigPoseResolverTests covers nested transform composition with parent rotation/scale, deterministic parent-before-child output, duplicate identities, missing parents, cycles, and multiple roots.

## Next integration step

Inspect the current Renderer source contract and add its adapter there. Do not add a Visualize dependency to the Gestures domain package or reproduce Visualize's draw/resource pipeline here.