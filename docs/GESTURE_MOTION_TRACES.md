# Gesture Motion Traces — point-by-point movement through time

**Status:** bounded deterministic CPU trace sampling is implemented. Analytic curve families, target-rig composition, renderer manifestation, and Physics handoff remain separate work.

## The idea

A Gesture is an ideal mathematical procedure, not a clip. A provider supplies stable names for the points/transforms that make up its target. At any sampled time, the evaluator returns the requested local configuration. Across time, each named point therefore has its own trajectory.

The same procedure can be inspected in two complementary ways:

1. **Solid configurations:** each sampled EvaluatedPose is a complete evaluated local pose snapshot. A spatial viewer can place these configurations along a time axis and render them as translucent/ghosted solids. Where many configurations overlap, the renderer can use density-aware compositing instead of allowing opaque duplicates to hide one another.
2. **Individual point trails:** each GestureTransformTrack contains the ordered samples for one provider-named transform. A viewer can draw each track as its own colored polyline through the 3D environment, so a head, hand, foot, tail, wheel, hinge, or tool tip can be followed independently.

The tracks are not unrelated scribbles: every point is sampled from the same procedure time and pose sequence. Their coordinated paths reveal the whole movement.

## Implemented API

~~~csharp
GestureMotionTrace trace = GestureMotionTraceSampler.Sample(
    gesture,
    durationSeconds: 1.2d,
    sampleCount: 120,
    variation: variation,
    identitySeed: 0xC0FFEEUL);

IReadOnlyList<EvaluatedPose> poses = trace.Poses;
IReadOnlyList<GestureTransformTrack> tracks = trace.Tracks;
GestureTransformTrack footPath = trace.TracksByTransform["left-foot"];
~~~

The sampler:

- evaluates the existing deterministic GestureEvaluator;
- includes elapsed-time endpoints zero and durationSeconds;
- accepts 2 through 4,096 samples;
- returns pose snapshots and tracks ordered by ordinal transform identity;
- records elapsed seconds and normalized procedure progress on each point;
- uses the same identity seed and variation profile throughout the trace;
- does not mutate the definition or an existing playback.

A track point's LocalTransform is exactly the value present in the corresponding sampled pose. If a provider omits a transform from a sampled pose, that track simply has no point at that sample time; consumers should preserve the resulting gap rather than inventing a position. A trace is disposable inspection output, not a new authority for runtime playback.

## Variation: fuzzy motion grounded in mathematics

The ideal procedure is the reference. Individual expression is bounded around it. Existing GestureVariation provides deterministic global speed deviation and root lateral offset, plus an optional GestureTrackVariationProfile. Each named track can declare its own normalized progression-offset range, tempo multiplier range, and translation-amplitude range. The evaluator derives stable phase, tempo, and amplitude samples from the transform name and playback channel seed, then maps those samples into the declared ranges. Wider phase and tempo ranges allow a looser, less synchronized expression; narrow ranges keep the point closer to the ideal timing. Different points therefore have different bounded fingerprints without frame-to-frame random jitter. EvaluatedPose exposes both global NormalizedProgress and per-transform TransformProgress; each trace point records both GestureProgress and TrackProgress.

The next domain increment is to expand the current piecewise-keyframe motion law with additional per-track function families and parameter envelopes: for example, Hermite/spline response, periodic functions, spring-response models, rotation/scale excursion ranges, and skill-conditioned bounds. Such a contract must declare units, coordinate frame, continuity, and whether it represents a target configuration, a measured observation, or a physical contribution. It must not disguise piecewise-linear keyframe corners as differentiable motion or manufacture acceleration where the derivative is undefined.

The current evaluator remains piecewise linear for translation/scale and uses quaternion spherical interpolation for rotation. Hermite/spline, periodic, spring-response, and constrained function families require their own explicit contracts and deterministic golden vectors before being called implemented.

## Source-backed JSON fixture

The .NET 10 tool at `tools/motion-trace-exporter` samples the real CPU evaluator and exports `docs/assets/gesture-motion-trace.json` with the exact source revision, provider-local coordinate semantics, pose snapshots, per-point tracks, and semantic anchors. The procedure set includes soccer movement/defense examples, the soldier catalog (`soldier.march`, `soldier.controlled-halt`, `soldier.tactical-advance`, and `soldier.salute`), and the source-backed Motion Studio mime catalogue (`mime.wall-resistance`, `mime.elevator-ride`, `mime.invisible-box`, `mime.rope-balance`, and `mime.digital-elevator-glitch`). All are sampled by the same CPU evaluator and preserve provider-local transform/anchor semantics. Soldier march uses bounded per-track phase, tempo, and translation-amplitude variation for feet and hands. Mime procedure records additionally export their authored phase IDs and normalized start/end progression in a `phases` array, allowing consumers to label the same source-backed trace with its authored performance beats without reconstructing or guessing them. Other procedure records carry an empty phase array because their catalogues do not currently define this phase metadata. CI generates and uploads this artifact for the Pages/Visualize consumer path; it is not manually redrawn or reimplemented in browser code. The Pages preview gate also requires the entrypoint to reference this generated fixture before it can deploy.

## Renderer / Visualize handoff

Gestures supplies:
- stable transform identity;
- elapsed time and normalized progression;
- sampled local transform values;
- solid pose snapshots;
- deterministic identity variation provenance.

Renderer/Visualize supplies:
- concrete target hierarchy and local-to-world composition after consuming the provider's mapping;
- stable, visually distinct track colors;
- 3D line/tube manifestation for each point trajectory;
- translucent pose ghosts and overlap/density compositing;
- observer-relative detail and fidelity.

Do not copy a rig schema into Gestures just to render a fixture. The target provider owns topology, registration pose, coordinate conventions, and transform mapping. A renderer must preserve track identity when fidelity changes; dropping distant detail must not rename or scramble channels.

## Physics handoff

A requested point trajectory is not a force and not proof of achieved movement. Physics owns body identity, mass/inertia, constraints, contact, collision, force/impulse, and achieved state. A consumer adapter must supply explicit coordinate frame, units, target identity, timing, and request semantics. Where a keyframe boundary is derivative-discontinuous, report the boundary rather than inventing acceleration.

## Sports example: one procedure, several very different kicks

A soccer strike is a coordinated full-body procedure with independent tracks for the support leg, striking leg, foot, pelvis, torso, arms, and head. Different authored procedures should produce different signatures:

- pass and driven pass;
- shot and clearance;
- volley and header;
- bicycle/scissor kick;
- stylized martial-arts or kung-fu kick.

The ball is also a moving target with its own procedure/trajectory. Gestures describes the player's intended articulation and contact window; Physics calculates actual contact geometry and resulting impulse/ball motion. A kick gesture must never directly assert a ball force or successful pass.

Players also need defensive response procedures: face-protection/flinch, hands-up guard, duck/turn-away, recoil, stumble, and recovery. The match consumer decides what the player perceived and whether an event is a foul, stoppage, throw-in, or restart. Physics supplies the actual collision/contact and out-of-bounds observations.

## Current limits

This implementation is a CPU trace sampler over the existing local-pose evaluator. It does not yet provide:
- a universal rig hierarchy, retargeting, or IK;
- analytic motion-law families beyond piecewise keyframe interpolation and quaternion slerp;\n- per-track rotation/scale excursion ranges and skill-conditioned parameter envelopes (current per-track ranges cover tempo, phase, and translation amplitude);
- local-to-world transform composition;
- line rendering, solid ghost rendering, or density-aware blending;
- a Physics request/response adapter or achieved physical trajectories;
- ball dynamics, foul decisions, or match simulation.

These are explicit next integrations, not capabilities inferred from a visualization.