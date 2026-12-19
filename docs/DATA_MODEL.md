# Gesture Data Model

![Living data-flow diagram showing normalized Gesture keyframes, supplied sampling inputs, stateless evaluation, and disposable pose output](assets/gesture-data-and-variation.svg)


## Normalized keyframes

Each keyframe has a time in the closed interval [0, 1]. A valid definition contains at least two frames, starts exactly at 0, ends exactly at 1, and uses strictly increasing times. This makes evaluation independent of the real duration chosen by the caller. Non-finite times are rejected when each keyframe is created.

The transform map is keyed by stable rig transform names. This first version does not impose a humanoid skeleton or assume a fixed number of joints. A provider may use a soldier rig, a vehicle mechanism, a hatch, or another named transform hierarchy. Transform position, rotation, and scale components must be finite; malformed data is rejected at the data boundary instead of propagating NaN or infinity through evaluation. The reference interpolator treats zero-length and sufficiently small quaternions as identity. Quaternion normalization scales components before computing their length, avoiding overflow for very large finite rotations.

## Transform interpolation

For a segment with normalized endpoints t0 and t1, interpolation amount is:

u = clamp((t - t0) / (t1 - t0), 0, 1)

- Position: linear interpolation.
- Scale: linear interpolation.
- Rotation: quaternion spherical interpolation, after normalizing inputs.

If a transform exists in only one endpoint, the current reference evaluator holds that transform across the segment. Consumers should not use a missing transform as an implicit instruction to delete a joint.

## Anchors

An anchor has a semantic name, a parent transform identifier, and a local transform. Examples might include cockpit-entry, left-hand-grip, ladder-rung-03, or operator-seat.

Anchor identifiers must be non-empty, and anchor transform components must be finite. Anchors express the spatial relationships needed to stage a procedure. They do not guarantee that the target is reachable or collision-free. The world/physics layer remains responsible for those questions.

## Evaluated output

EvaluatedPose contains normalized progress, a completion indication based on elapsed time and configured duration, the evaluated local transform map, and a separate deterministic root offset for individual variation.

The root offset is a presentation input, not a command to move the authoritative entity. If gameplay requires actual locomotion, that must be computed and committed by the simulation/behavior layer.

## Per-track variation ranges

`GestureTrackVariationProfile` maps provider-named transforms to immutable `GestureTrackVariationRange` values. Each range defines a bounded normalized progression offset, a positive tempo multiplier, and a bounded translation-amplitude multiplier. The CPU evaluator derives deterministic samples from the stable transform name and playback channel seed, applies the configured ranges, and reports each track's effective progression in `EvaluatedPose.TransformProgress`. Unconfigured tracks retain the global variation defaults. A wider progression range permits more individual phase divergence; a zero-width range keeps the track on the ideal global progression.

## Inspectable motion traces

`GestureMotionTraceSampler.Sample` evaluates a definition at a bounded number of evenly spaced elapsed-time samples across the closed interval from zero through the requested duration. It returns:

- ordered `EvaluatedPose` snapshots, suitable for rendering translucent solid configurations;
- one `GestureTransformTrack` per provider-named transform, each containing elapsed time, normalized progress, and the exact local transform sampled at that instant;
- stable ordinal track ordering and lookup by transform name.

This is a disposable inspection result. It does not change the definition or playback, infer a parent/child rig hierarchy, compose local values into world space, derive force, or claim that Physics achieved the requested path. Renderer/Visualize owns track colors, line rendering, ghost-pose density, blending, and observer-relative detail. The complete boundary is described in [Gesture Motion Traces](GESTURE_MOTION_TRACES.md).

## Deliberately not frozen yet

The first model intentionally does not define a universal humanoid bone schema, collision or IK solving, event tracks, a GPU texture/buffer layout, network serialization, a full constraint solver, or automatic FSM construction. These require concrete consumer scenarios and tests before they become package commitments.
