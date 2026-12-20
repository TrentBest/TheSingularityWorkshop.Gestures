# Visualize browser manifestation handoff

## Provider-owned path

Visualize `development` now owns the browser manifestation path used by this domain:

- C# exporter: `src/GPU/VisualizerFrameSubmissionExporter.cs`
- Versioned transport: `visualize.browser-submission.v1`
- Browser decoder: `samples/ArrayFirstWorkload/WebGpuRunner/browser-submission.mjs`
- WebGPU backend: `samples/ArrayFirstWorkload/WebGpuRunner/browser-webgpu-backend.mjs`
- Browser host: `samples/ArrayFirstWorkload/WebGpuRunner/visualizer-frame.html`
- Provider coordination: [Visualize #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62)
- Exact provider revision: [8aa0f83c78fbdc9e03df7de69c8e2e1704e79c6e](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/8aa0f83c78fbdc9e03df7de69c8e2e1704e79c6e)
- Provider build/tests: [run #50551702093](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702093)
- Provider Pages publication: [run #50551702357](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702357)

The browser backend consumes all ordered indexed non-instanced commands in one depth-tested render pass, supports opaque and alpha-blended transparent material variants, preserves supplied transparent order, reuses geometry by logical ID/revision, and recreates its depth attachment when the surface size changes. The host supplies the WebGPU device and configured canvas context; Visualize owns backend resource realization, ordered draw execution, and its resource disposal.

The exact public preview route is expected at:

`https://trentbest.github.io/TheSingularityWorkshop.Visualize/samples/ArrayFirstWorkload/WebGpuRunner/visualizer-frame.html`

The page is a DEVELOPMENT PREVIEW. It accepts a JSON file exported by the Visualize C# exporter; it is not yet a Gestures Motion Studio or a generic first-person experience shell.

## Gestures data is not yet a Visualize frame

Gestures' CI exporter currently emits `gestures.motion-trace.v1`:

- procedure identity and stable variation seed;
- local requested transforms, per-pose progress, and per-track progress;
- anchor names and parent-joint labels;
- exact Gestures source repository/revision;
- coordinate frame `gesture.local`, provider-defined units, and `requested-motion-only` physical status.

That is intentionally not the Visualize frame envelope. It contains no resolved rig hierarchy, world transforms, camera/view/projection, Visualize geometry/material resources, Renderer observer provenance, or achieved Physics state. Renaming fields or writing a JavaScript pose evaluator would not make the formats equivalent.

## Smallest valid integration sequence

1. **Rig contract first:** consume the actual anchor/joint semantics and define a versioned, tested mapping from a selected Gesture procedure's local transforms to a real rig hierarchy. The existing planar armature/IK prototypes are not a general 3D skeletal hierarchy.
2. **Scene adapter:** build a C# consumer-side adapter that owns stable geometry/material/resource IDs and emits a real Visualize `VisualizerFrame` plus resource provider. It must preserve Gestures source revision and the requested-motion-only status in provenance/diagnostics.
3. **Renderer observer handoff:** use the actual Renderer observer/frame contracts. Do not invent camera matrices, observer IDs, coordinate units, or Event Horizon buckets in a Gestures-specific browser module.
4. **Exporter:** serialize through Visualize's `VisualizerFrameSubmissionExporter`; do not hand-author a second JSON dialect.
5. **Browser manifestation:** use the Visualize decoder/backend/host contract. Extend the provider only through Visualize-owned changes when instancing, retained-image composition, multiple-frame playback, or additional resource kinds are required.
6. **Acceptance:** test source-to-envelope parity, resource identity/revision behavior, invalid input rejection, exact source provenance, browser interaction, and visible pixels. Distinguish mocked API tests, software-WebGPU pixel evidence, and physical-GPU evidence.

## Ownership and non-claims

- Gestures owns procedure definitions, deterministic evaluation, variation, rig-mapping adapter tests, and requested-motion evidence.
- Renderer owns observer-relative representation and frame policy.
- Visualize owns browser decoding, scene manifestation, WebGPU resource realization, and GPU-facing presentation.
- Physics owns contact, constraints, collision, forces, and achieved physical state.
- Experiences/host owns FPS locomotion, collision/reachability, input, interaction dispatch, accessibility, and lifecycle.
- StoryBuilder owns destination, authored scene/beat chronology, and visitor route.

Do not describe the provider sample as a completed Motion Studio, live MyVR input, Physics-verified motion, instanced crowd renderer, retained-image compositor, or physical-GPU performance result. The development Pages lane remains disabled in Gestures until a real Visualize-backed full-screen entrypoint exists. NuGet remains frozen; `master` remains immutable.
