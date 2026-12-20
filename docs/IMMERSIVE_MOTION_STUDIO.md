# Immersive Motion Studio — 3D experience contract

> **Owner direction:** Gestures is never a conventional webpage. GitHub Pages is only a delivery envelope. The product is a spatial, interactive 3D experience in which a visitor learns by acting inside a place.

This document supersedes the old assumption that a collection of HTML labs, cards, and 2D canvases is an acceptable final Pages experience. Those artifacts remain useful as engineering evidence and temporary reference fixtures; they are not the destination.

## Experience identity

**Domain role:** The Motion Studio is where intent becomes a reusable physical procedure, where a procedure can drive an actor, and where requested movement is distinguished from achieved physical outcome.

**Visitor promise:** enter a working motion laboratory, approach a rig, attempt an action, see the system interpret the attempt, inspect the procedure that describes it, and compare the requested motion with the evidence available from the owning systems.

The experience should feel like a place in the Workshop universe—not a website with a 3D model embedded in it.

## Non-negotiable presentation rules

- **Technology sovereignty:** this experience must use only the Workshop-owned rendering, visualization, host, interaction, and domain path. GitHub and the owner's OpenClaw are the only permitted external platforms/services. Three.js and all third-party scene/rendering engines are prohibited. See the [Technology Sovereignty Policy](TECHNOLOGY_POLICY.md); a browser target is not permission to import a web engine.

- Start in a full-screen 3D world, not a hero section, card grid, nav bar, or document index.
- First-person movement is the primary interaction: WASD/arrows to move, mouse to look, click to interact. Provide keyboard-only focus/interaction alternatives and a clear way to release pointer lock.
- Teach through spatial stations, manipulable rigs, diegetic projections, and consequential experiments. No floating documentation checklist or sequence of “press E on three crew members” gates.
- Keep essential controls and feedback in a compact diegetic HUD. The HUD supports the world; it is not a webpage layout.
- Offer reduced-motion and no-audio operation. Voice/SFX can enrich but never gate comprehension.
- Preserve accessibility: keyboard navigation, visible focus, readable contrast, captions/transcripts for optional voice, and a skip/exit route.
- Use the shared Workshop scene grammar and story records supplied by StoryBuilder. Do not invent destination IDs, character names, scene IDs, dialogue, or chronology in this repository.
- Use Renderer/Visualize or an existing host's real scene contracts where they fit. Do not create a second rendering framework merely to make a demo.
- The owner has explicitly authorized frequent GitHub Pages deployment from `development`, with two honest lanes. **Development preview:** an opt-in `developmentPreview` manifest entry must point to a real full-screen 3D entrypoint that declares the Visualize browser provider and a visible `DEVELOPMENT PREVIEW` label; once enabled, successful `development` pushes deploy it through CiAi and route the Pages root to that preview. The preview is explicitly incomplete and does not satisfy final readiness. **Accepted experience:** the separate full immersive acceptance gate and validated StoryBuilder references must all pass before the preview label is removed and the accepted entrypoint is deployed. The preview lane is currently declared but disabled until the Visualize-backed 3D entrypoint exists. NuGet publication remains separately gated and frozen.

## Existing 3D substrate to build on

Visualize already owns a useful spatial reference implementation: [Starbase 01 WebGPU Exterior Survey](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner). It has deterministic procedural 3D geometry, depth-tested WebGPU rendering, a perspective observer, an arrival camera path, and a bounded first-person hangar walkabout with WASD/arrows. Its README is explicit that this is camera navigation—not Physics locomotion or collision—and that it does not yet connect a live Renderer-selected frame. The [Soldier Field WebGPU runner](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/SoldierField/WebGpuRunner) supplies a second useful reference for stable semantic rig-part identities and a 3D actor silhouette.

These are Visualize-owned samples, not Gestures-owned runtime APIs or drop-in dependencies. The correct next step is a bounded cross-repository handoff: agree on the host/scene/frame contract, let Visualize retain rendering and scene manifestation, and let Gestures provide procedure/evaluator data through a small adapter. Do not copy the sample wholesale into Gestures or claim that the current WebGPU runner already animates a Gesture rig.

Visualize has advanced the exporter-to-browser seam into a real ordered multi-command WebGPU path: the C# `VisualizerFrameSubmissionExporter` emits the versioned `visualize.browser-submission.v1` envelope; the Visualize-owned browser decoder validates it into a detached immutable snapshot; and the WebGPU backend draws every ordered indexed non-instanced command in one depth-tested pass, with opaque/transparent material variants, per-command uniforms, geometry revision reuse, depth resize, and backend-owned resource disposal. The browser host supplies the device and configured canvas context. The exact provider revision [8aa0f83](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/8aa0f83c78fbdc9e03df7de69c8e2e1704e79c6e) passed [Visualize build/tests](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702093) and [development Pages deployment](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702357). The [browser frame host](https://trentbest.github.io/TheSingularityWorkshop.Visualize/samples/ArrayFirstWorkload/WebGpuRunner/visualizer-frame.html) is a labelled DEVELOPMENT PREVIEW and accepts Visualize-exported JSON. It is not yet a Gestures Motion Studio: Gestures' `gestures.motion-trace.v1` remains local requested-pose data and has no resolved 3D rig, world transforms, Visualize resource set, Renderer observer provenance, or Physics achieved state. Instancing, retained-image pixel resolution, multi-frame playback, and a first-person host remain gaps. See [Visualize Browser Handoff](VISUALIZE_BROWSER_HANDOFF.md) and [Visualize #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62); Gestures will consume this provider rather than copy its runner or create a parallel backend.

## The visitor's spatial journey

The following are technical station roles, not StoryBuilder canon or assigned scene names. StoryBuilder owns the actual scene/beat identities and route.

### 1. Intent acquisition chamber

The visitor reaches toward a target, selects an action, or performs a short controller-like gesture. The experience shows the distinction between:

- raw host observation (position, orientation, timestamp, coordinate frame, confidence/tracking quality);
- interpreted semantic intent (for example, Reach, Grip, Pull, Release);
- an affordance decision (accepted, rejected, stale, wrong frame, outside target, expired);
- host policy (whether the intent is permitted to cause an action).

The browser experience can begin with explicitly synthetic input observations. It must label them as synthetic and must not claim live MyVR hand/controller capture. Device acquisition, calibration, coordinate conversion, and session timestamps belong to the host.

**Proof already available:** the spatial-affordance evaluator and its tests cover target shape, effector/frame identity, tracking quality, freshness, timing, expiry, and tolerance. Reuse the actual C#-generated decision fixture where available; do not reimplement the evaluator in JavaScript and call it equivalent.

### 2. Procedure workbench

The visitor assembles a procedure from ordered phases and sees how changing the definition changes the contract:

- phase identity and order;
- semantic effector and anchor;
- normalized availability interval;
- host-defined completion-evidence key;
- synchronization groups and maximum trigger-time skew.

The immutable GestureActionProcedure definition is implemented and tested. The experience should expose its actual values, validation rules, and serialized evidence—not a fictional live runtime. Host input capture, trigger timestamp comparison, completion/interruption/blocking adjudication, and authorization remain separate work.

### 3. Articulated rig arena

This is the visual centrepiece: at least one humanoid rig and one non-humanoid or mechanism rig, with visible joints, effectors, anchors, and target frames. Visitors select a procedure and see the actor attempt it. A successful teaching sequence should make it obvious that a shared procedure can be applied to different identities and target mechanisms.

**Current implementation boundary:** the base `GestureEvaluator` still emits independently named local transforms; it does not itself resolve a target rig hierarchy. However, Gestures now has separate, test-backed planar kinematic prototypes: `StatefulJointNode` composes a parent/child link hierarchy with full and dirty-path incremental evaluation; `StatefulPlanarIkController` connects constrained two-link geometry to retained, speed-limited hinges and reports measured endpoint error; and `StatefulPlanarArmature` wraps a two-link armature in a versioned episode/step action and observation envelope. These are real CPU kinematic capabilities, not just presentation samples. They remain strictly planar research prototypes—not a general 3D skeletal rig, retargeting system, arbitrary joint graph interchange format, GPU solver, or physical actuator. The rig exhibit can therefore show an honest 2D/planar kinematics instrument and its requested → accepted → achieved kinematic values as source-backed evidence. Any 3D humanoid/mechanism articulation beyond that must be visibly marked presentation-only until a tested 3D contract exists. See [Stateful IK Prototype](STATEFUL_IK_PROTOTYPE.md) and [Articulated Motion Contract Proposal](ARTICULATED_MOTION_CONTRACT_PROPOSAL.md).

### 4. Coordination floor

Show one ideal procedure shared by multiple identities. Let the visitor vary cohort size, stable identity seed, timing tolerance, and variation envelope. Make individual differences visible without turning the population into random noise.

Distinguish three evidence classes in-world:
- C#-generated/evaluator-backed traces;
- benchmarked workloads with exact machine, build, and scenario provenance;
- illustrative browser presentation or representative samples.

The 100,000-actor view must never be described as a 100,000-agent performance result unless the actual benchmark measured that workload.

### 5. Requested-versus-achieved observatory

The core lesson is that a requested procedure is not proof of physical success. The intended final comparison is:

1. requested procedure and evaluated pose;
2. Physics-owned achieved state;
3. contact/constraint observations and residual;
4. host-owned task completion decision;
5. Renderer-selected observer-relative representation.

Physics is authoritative for physical outcomes. Renderer chooses representation; Visualize manifests it. Until a real Physics handoff is connected and independently tested, this station must be marked as future or use an explicitly synthetic fixture. Never fabricate collision, contact, material response, or achieved-state data.

### 6. Evidence vault

The visitor can inspect the exact definition, input observations, evaluator output, source revision, tests, benchmark provenance, and limitations from inside the world. Evidence is a diegetic projection or instrument, not a link farm. External source links are optional exits, not the primary experience.

## Architecture and domain ownership

| Concern | Owner |
|---|---|
| Canon, characters, dialogue, scene/beat order, chronology, destination identity and shared route | StoryBuilder |
| Procedure definitions, deterministic reference evaluation, validated spatial-affordance decisions, technical evidence | Gestures |
| Device/session input, tracking, calibration, coordinate/timestamp conversion, authorization and host action policy | Host (for example MyVR / Experience) |
| Contact, constraints, forces, environmental response, achieved physical state | Physics |
| Observer context, visibility, fidelity and representation selection | Renderer |
| Scene/frame manifestation and GPU-facing presentation | Visualize |
| Semantic controls and accessible HUD | GUI / host |
| Lesson objectives, teaching progression and assessment | Learning |

No runtime dependency should be introduced merely to display a link or share story metadata. Stable StoryBuilder references are consumed as authored data once the canonical records are supplied.

## Technical delivery sequence

1. **StoryBuilder handoff:** obtain destination ID, canonical scene/beat references, entry/exit links, place context, and approved character/voice records. Until then, the Motion Studio identity and station names remain technical proposals.
2. **3D shell:** replace the conventional Pages landing surface with a full-screen spatial scene, movement/look controls, spatial stations, interaction ray, compact diegetic HUD, reduced-motion path, and accessible fallback controls.
3. **Real intent trace:** feed a deterministic synthetic observation fixture through the actual Gestures spatial evaluator and display the exact decision/reason. Keep host-captured observations a later adapter.
4. **Procedure-to-rig adapter:** define and test the articulated kinematic contract; drive the rig from real evaluated channels. Keep presentation-only animation visibly separate from evaluator output.
5. **Multi-actor demonstration:** reuse real scheduler/evaluator output, stable identities, and measured cohort workloads.
6. **Physics handoff:** coordinate with Physics owners and compare requested with achieved state only after the contract and tests exist.
7. **Renderer/Visualize integration:** use existing observer and scene/frame contracts, with explicit CPU/GPU and presentation provenance.
8. **Exact-head validation:** browser acceptance, source tests, accessibility checks, fixture parity, Pages artifact assembly, and provenance all pass on the same commit. Once the gate passes, the owner's standing authorization allows that successful `development` push to deploy through CiAi automatically.

## Acceptance gate — this is not a webpage

The experience is not ready merely because the HTML validates or Pages uploads an artifact. Review must confirm:

- the first meaningful view is an explorable 3D world;
- the visitor can move, look, interact, and exit without reading a webpage;
- at least one intent-to-affordance demonstration uses actual evaluator evidence;
- the procedure definition and its validation are inspectable;
- any rig animation clearly identifies evaluator-driven values versus presentation-only articulation;
- no live device tracking, IK, Physics outcome, GPU evaluation, or StoryBuilder canon is claimed without corresponding implementation evidence;
- reduced-motion, keyboard-only, readable HUD, and no-audio paths work;
- the experience uses canonical StoryBuilder destination/scene records when supplied;
- build/test/artifact evidence refers to the exact candidate commit.

## Current status

- Deterministic CPU pose evaluation and generated transform samples: implemented and tested.\n- Deterministic per-track tempo/phase/amplitude envelopes and bounded pose/trail trace sampling: implemented with dedicated tests; CI evidence for the newest commits is pending.
- Spatial-affordance evaluator and synthetic-observation decision evidence: implemented and tested.
- Immutable ordered action-procedure definition with synchronization groups: implemented and tested.
- Host input capture, device mapping, action lifecycle adjudication, articulated joint contract/IK, and Physics achieved-state handoff: not yet implemented as complete Gestures runtime capabilities.
- Current docs/index.html and docs/motion-studio.html: legacy conventional HTML/2D-canvas evidence surfaces; not accepted as the final visitor experience.
- StoryBuilder destination identity, scene/beat canon, and route: requested in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21); awaiting canonical response.
- Pages deployment: automatic `development`-push deployment is owner-authorized after full acceptance; the current candidate is not ready, so no deployment has occurred.
- Publication manifest: [docs/experience-manifest.json](experience-manifest.json) remains `readiness: planned`. The normal and manual recovery workflows both fail closed; they will not assemble or deploy the legacy HTML site.
- Gate evidence: [CI run #49025742251](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/49025742251) passed build/tests/package creation and generated-evidence checks at source commit `d914c4e`. The Pages-readiness job succeeded but correctly reported missing 3D/acceptance criteria; Pages artifact preparation, deployment, and NuGet publication were skipped. The branch's later changes are generated Sith Policy evidence only.

The target is a living 3D laboratory where a visitor learns Gestures by using it—not a web page that tells them what Gestures might eventually do.
