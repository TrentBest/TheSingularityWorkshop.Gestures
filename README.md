![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# ✳️ 00 The Singularity Workshop — Gestures

[![Build](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/workflows/build.yml/badge.svg?branch=development)](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/workflows/build.yml)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

![](docs/assets/dividers/star-gold.svg)

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/workflows/sith-policy.yml)

## Branch policy

This repository follows the two-branch Sith policy:

- **`development`** is the active integration branch for current source, dependency integration, builds, tests, and documentation.
- **`master`** is the release-aligned branch and preserves the last published/released state. It is not the place for ongoing development work.

Keep routine changes on `development`. Promotion to `master`, NuGet publication, and external releases remain separate governed actions. The owner has authorized automatic GitHub Pages deployment from successful `development` pushes once `docs/experience-manifest.json` marks the full-screen 3D experience ready and every acceptance gate passes. The canonical build workflow still fails closed against the legacy webpage; the manual recovery workflow remains an explicit `deploy: true` dispatch through CiAi. The current Motion Studio candidate is not ready, so this authorization does not imply that a deployment has occurred. Site deployment does not change the roles of the two branches.

**Technology sovereignty is mandatory:** GitHub and the owner's OpenClaw are the only permitted external platforms/services; the product technology stack is Workshop-owned. **Three.js and third-party engines/renderers are prohibited.** Do not scaffold, recommend, CDN-load, or add them to consumer examples. Read the [Technology Sovereignty Policy](docs/TECHNOLOGY_POLICY.md), [Documentation Index](docs/DOCUMENTATION_INDEX.md), and [Implementation/Documentation Matrix](docs/IMPLEMENTATION_DOCUMENTATION_MATRIX.md) before contributing. The shared editorial and evidence contract is the [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).
**Procedural physical action, represented as data and evaluated deterministically.**

**SURPS sourcebooks:** [Browse the Gestures domain catalogue](docs/books/index.md) — procedural evaluation and embodied provider selection.

**Gestures is the reusable domain of motion — anything that moves.** It describes and evaluates trajectories, articulation, motion response, variation, and coordination across segmented creatures (including the existing snake-rig proof), quadrupeds, winged creatures, humanoids, mechanisms, vehicles, and populations. It is not a humanoid animation system or a universal skeleton schema. The current deterministic CPU evaluator and supporting research are the foundation, not a claim that every motion layer or solver is complete. See [Motion Domain and Divergent Rigs](docs/MOTION_DOMAIN_AND_DIVERGENT_RIGS.md) for the architecture and evidence plan.

TheSingularityWorkshop.Gestures is the reusable model and CPU reference evaluator for physical procedures: pose keyframes, interpolation, progression, stable individual variation, and evaluated pose output. It lets a capability describe how an interaction physically happens without requiring every consumer to author a conventional baked animation clip.

> **Status: early alpha foundation with research prototypes.** The deterministic CPU evaluator remains the small reference contract; it is not a complete animation system, physics solver, or GPU evaluator. Additional research prototypes now cover planar kinematics, speed-limited hinges, stateful joint hierarchies, a versioned two-link planar armature action/observation envelope, contact observations and recovery policy, movement-course evaluation, and a generated skill-distribution SVG demo. These are test-backed experiments, not a claim of a production-ready IK or physical contact solver. The build workflow packages the project and exposes a manual, boolean-gated NuGet publish path from `development`; pushes alone do not publish.

## 🟦 01 What

**Place in the Workshop universe — the Motion Studio (technical proposal; StoryBuilder canon pending).** Gestures is the Workshop's movement and physical-procedure laboratory: it defines reusable procedures and deterministic reference evaluation for people, creatures, crews, crowds, and articulated mechanisms. Its intended visitor experience is a first-person, explorable 3D laboratory—not a conventional website. StoryBuilder owns destination identity, characters, scene/beat continuity, and route; Gestures owns procedure contracts and implementation evidence; Physics owns physical outcomes; Renderer/Visualize own observer-relative representation and manifestation. The technical experience contract is in [Immersive Motion Studio](docs/IMMERSIVE_MOTION_STUDIO.md), with cross-repository coordination in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21). The current HTML exhibits are legacy evidence surfaces, not the final destination. The first source-backed performer procedures are catalogued in [Motion Studio Mime Gesture Catalog](docs/MOTION_STUDIO_MIME_GESTURES.md), with their exploratory cross-repository framing in [Workshop Mime Circuit](docs/WORKSHOP_MIME_CIRCUIT.md).

![](docs/assets/dividers/blue.svg)

A Gesture is more than a list of poses. It describes a physical procedure whose progress can be evaluated at a given time, with optional deterministic variation bounded around ideal motion. The new `GestureTrackVariationProfile` lets each named point vary within its own deterministic phase/amplitude ranges. `GestureMotionTraceSampler` turns those evaluations into inspectable solid pose snapshots plus one ordered local-space trajectory for every named transform. This is trace data for Renderer/Visualize—not a world-space path, rig solver, or Physics result. See [Gesture Motion Traces](docs/GESTURE_MOTION_TRACES.md). The initial [Soccer Gesture Catalog](docs/SOCCER_GESTURE_CATALOG.md) demonstrates distinct player strikes, protective responses, timed contact anchors, throw-in synchronization, and Physics-owned ball-flight intent.

**External consumer entry point:** [Consumer Quickstart](docs/CONSUMER_QUICKSTART.md) documents the implemented .NET 10 API with examples for definitions, deterministic playback, provider discovery/eligibility, and multi-effector action contracts. A separate executable [external-consumer proof](samples/external-consumer/README.md) references only the Gestures project, exercises definition/playback/cancellation/trace sampling, and runs in the build workflow; this is source-project integration evidence, not a NuGet package-consumption or release claim.

**Beyond pose playback:** the [Procedure-to-Physical-Action model](docs/PROCEDURE_TO_PHYSICAL_ACTION.md) explains how Gestures can guide player actions (hand placement, synchronized triggers, lever pulls, combat affordances), provide articulated motion targets, and hand off to Physics for achieved movement, contact, and material response. It also distinguishes this direction from today's implemented evaluator: per-joint dynamics, material-aware damage, player-input cue runtime, and skill-conditioned aim are future integration/research, not current package guarantees. The Workshop is optimizing and composing proven techniques around a coherent procedure contract—not claiming to replace classical mechanics, biomechanics, robotics, or motor control.

**Adaptive, player-facing action guidance:** [Review the Spatial Acceptance Lab source](docs/spatial-affordance-lab.html) · [Spatial Affordance Evaluation contract](docs/SPATIAL_AFFORDANCE_EVALUATION.md) · [Adaptive Gesture Guidance](docs/ADAPTIVE_GESTURE_GUIDANCE.md) defines spatial ghost affordances, difficulty-aware acceptance windows, learned combat procedures, skill-shaped archery forecasts, and the elemental-weaving flagship. The first deterministic [spatial affordance evaluator](docs/SPATIAL_AFFORDANCE_EVALUATION.md) is implemented with unit tests for sphere/box targets, effector/frame identity, tracking quality, timing, expiry, and tolerance. Exact-source build/test/package workflow [#49075205274](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/49075205274) passed on `e07376382bc385206ff8907702eb4c1de7d82235`; the Pages-readiness gate correctly refused the still-planned immersive experience, and Pages packaging/deployment plus NuGet publication were skipped. MyVR controller/hand acquisition, coordinate conversion, ghost rendering, multi-effector synchronization, action recognition, and magical weaving are not claimed as implemented.

**Composable capability packaging:** [Gesture and Magic MicroBundle Composition](docs/GESTURE_MICROBUNDLE_COMPOSITION.md) defines reusable Gesture-owned procedure/spatial-affordance bundles and Experience-owned magic capabilities, with explicit domain ownership and the MicroBundleDomain → MicroBundleRepository → FSM_COS boundaries. Two in-repository adapters now implement the published MicroBundleDomain 1.0.1 runtime contract, and a separate integration test composes both through the published FSM_COS 0.1.0-alpha.6 numeric path. They are not published Gestures packages or portable ontology artifacts; multi-effector synchronization, source-mode portable composition, and the magic runtime remain future work. Exact-head [build/test/package workflow #49194030099](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/49194030099) passed on `4d2de9ede9231c3dff2ae2d13dc5a7dc712db611`: the solution test step includes the separate FSM_COS 0.1.0-alpha.6 composition test project, and the workflow independently built the adapter against pinned MicroBundleDomain development source. This verifies the published numeric composition path and source-mode adapter compile—not portable ontology composition.

Examples include a soldier entering a vehicle cockpit using anchors supplied by the vehicle, climbing through a hatch, operating a mechanism, or coordinated marching where individuals share an ideal procedure without moving as perfect copies. The [Speech Scene and Soldier Population plan](docs/SPEECH_SCENE_POPULATION.md) applies these principles to an advisor's salute and shoulder-guided balcony entrance, a city-wide crowd response, broadcast-screen echoes, and observer-relative event-horizon representations. Its animated [scene-population map](docs/assets/speech-scene-population.svg) remains conceptual. Separately, the [crowd-response schedule SVG](docs/assets/crowd-response-schedule.svg) is generated from actual `CrowdResponseScheduler` output; it demonstrates scheduled intent, not completed movement or acoustic arrival.

## 🪖 Provider-driven capability acquisition and crewing

[Provider-driven Capability Acquisition and Crewing](docs/PROVIDER_DRIVEN_CAPABILITY_ACQUISITION_AND_CREWING.md) captures the raWWar-originating principle: actors bring learned capabilities, environments expose their own procedures, and registration binds compatible actor rigs to a provider's concrete target. The first registration-compatibility contract is now implemented and tested: versioned provider registration profiles identify a distinct registration-pose Gesture and required semantic anchors/effectors; `GestureRegistrationEvaluator` reports compatibility and missing requirements for a named actor/target instance pair. This is a pure compatibility result—not a live registration, rig-mapping adapter, role qualification ledger, station allocator, physical occupancy proof, or complete crew runtime.

## 🐇 Rabbit and soldier consumer proofs

The [Rabbit and Soldier Consumer Vertical Slices](docs/RABBIT_AND_SOLDIER_CONSUMER_VERTICAL_SLICES.md) define two deliberately different consumers of the same engine-neutral procedure/evaluation foundation. The rabbit proof now has a public [Rabbit Gesture Catalog](docs/RABBIT_ARTICULATED_GESTURE_FIXTURE.md) with nine species-specific procedures: rest, listen, sniff, graze, groom, startle, hop, flee, and dig. Catalog tests distinguish breathing/chewing/self-care/investigation/alert behaviours, verify independent ear motion, hindquarter-driven evasive bounds, and continuity at authored phase boundaries. Stable identity-keyed per-transform translation-amplitude variation gives individuals distinct but replayable motion fingerprints. A separate [Canid Gesture Catalog](docs/CANID_GESTURE_CATALOG.md) now provides a closed fox stride reference and a stable dog resting pose, with explicit axial, bilateral limb/paw, and segmented-tail channels; root travel and behaviour remain consumer-owned. [SingularityBunnies](https://github.com/TrentBest/SingularityBunnies) now pins this source and has a native .NET 10 consumer adapter with deterministic replay, iteration-order independence, and rig-mapping diagnostics. This is a native reference-evaluation proof; it is not yet a live FSM_API articulation hierarchy, concrete asset retargeting, browser Pages integration, or Physics-backed tunneling. The soldier side now has a public [Soldier Gesture Catalog](docs/SOLDIER_MOVEMENT_GESTURE.md) with tactical advance, alternating march, controlled halt, and salute procedures; provider-defined weapon-support/control anchors remain part of the tactical-advance example. raWWar still owns orders, formation, qualification, and consequences. FSM_API owns Bunnies behavioral state, raWWar owns soldier intent/formation/consequences, Physics owns achieved physical outcomes, and StoryBuilder owns destination canon and authored visitor route.

## 🟣 02 Why

![](docs/assets/dividers/violet.svg)

Baked animation clips can be useful, but they often encode a finished performance rather than a reusable procedure that can adapt to identity, context, and a desired level of variation. Gestures aims to make the procedure and its transition rules reusable data.

The ideal Gesture establishes the intended action. Each entity's stable seed and experience/context profile influence bounded parameters of the motion itself. Green soldiers can have broader variation ranges; veterans can have tighter ranges while remaining individually distinct. The goal is coherent variation, not per-frame random noise. The current experience-profile sampler only bounds the evaluator's speed and root lateral-offset channels; it does not yet model joint-level competence or per-joint skill. The scalar spring-damper is a separate, timestep-sensitive research primitive and is not integrated into `GestureEvaluator`.

For the semantic classification question—where Gesture concepts sit in the Workshop's nine-position ontology, and how addresses differ from providers and runtime composition—see the [Gesture Ontology Mapping](docs/GESTURE_ONTOLOGY_MAPPING.md). It now records the canonical layer names (Paradigm, Domain, Kingdom, Phylum, Class, Order, Family, Genus, Species); the approved Gesture-specific vocabulary and integer coordinates still require ontology-owner review.

For entity-specific discovery, the new [Ontology-Provided Articulated Profiles](docs/ONTOLOGY_PROVIDED_ARTICULATED_PROFILES.md) direction makes the ontology the default entry point for an entity's armature and Gesture catalog. A cat resolves a feline armature and feline procedures rather than borrowing a humanoid rig; concrete rig compatibility still requires validation by the consumer adapter. This is a design contract, not yet an implemented ontology loader or armature schema. The first executable feline evaluator fixture is documented in [Feline Articulated Gesture Fixture](docs/FELINE_ARTICULATED_GESTURE_FIXTURE.md); it demonstrates quadruped-specific transform roles without claiming ontology resolution or a production armature schema.

For runtime-authored activities, the [Activity Ontology and Fluent Authoring contract](docs/ACTIVITY_ONTOLOGY_AND_FLUENT_AUTHORING.md) separates reusable Gesture procedures, provider offers, versioned activity definitions, live sessions, participant assignments, and validated runtime patches. It treats flash mobs, tag, hide-and-seek, and starport choreography as distinct activity definitions that reuse common machinery. The first executable slice now includes an immutable versioned definition model and tested fluent builder for classifications, phases, role bounds, and Gesture references. Runtime session patching and a general activity coordinator remain planned. For the next level beyond independent crowd reactions, [The Gestures Ecosystem](docs/MULTI_PARTICIPANT_CHOREOGRAPHY.md) treats a crowd as both a consumer and a workload that drives reusable coordination and population-execution capabilities: batching compatible work, reusing shared inputs, stable per-identity results, and measured update cadence. Parties, partner/group dancing, and role-based team activities are distinct applications of shared primitives—not the whole ecosystem. These are architectural goals, not claims that a population batch engine or social simulator is already implemented. The player-led [Marching Orders and Cohort Scale](docs/MARCHING_ORDERS_AND_COHORT_SCALE.md) plan applies these principles to Fall In → March → Halt, delegated command hierarchy, observable acknowledgements, and measured population/fidelity tiers; it is an architecture plan, not an implemented army system. The same ecosystem also spans local place environments, attention-grabbing stimuli, gated transitions between buildings and streets, and persistent agent consequences: for example, a Digiten who notices puppies, buys one, carries it home, later buys dog food, and visits a dog park. The [place, attention, and continuity model](docs/MULTI_PARTICIPANT_CHOREOGRAPHY.md#places-attention-and-continuity-across-the-world) defines this as a causal world simulation, not one oversized crowd animation. Crowd-flow contracts describe activity-authored entrances/exits and four common traversal intents; see [Crowd Flow Reference](docs/CROWD_FLOW_REFERENCE.md). The first deterministic CPU route-following stepper is now implemented and tested, including per-agent state, host segment-clear queries, yielding/rejoining, exit completion, and bounded group-centering. It is not yet a pathfinder, geometric local-avoidance or queue solver, collision system, or population-scale performance proof. For reusable performer, crew, camera, and equipment procedures in the proposed data-driven filming environment, see the [Singularity Studios Gesture Plan](docs/SINGULARITY_STUDIOS_GESTURE_PLAN.md) and its [WebPageLLM integration handoff](https://github.com/TrentBest/WebPage/blob/development/docs/integrations/SINGULARITY_STUDIOS_WEBPAGELLM_HANDOFF.md), and the [AnyApp desktop handoff](https://github.com/TrentBest/AnyApp/blob/development/docs/integrations/SINGULARITY_STUDIOS_ANYAPP_HANDOFF.md).

## 🔺 03 How

![](docs/assets/dividers/triangle-red.svg)

```text
Capability / Gesture Provider
           | defines physical procedure
           v
    GestureDefinition -- anchors + keyframes
           |
           v
 CPU reference evaluator -- stable identity + bounded variation
           |
           v
     EvaluatedPose -------- disposable presentation input
           |
           v
 Renderer selects fidelity -> Visualize executes GPU presentation
```

Each part has a clear owner:

- **Gestures** owns Gesture data, anchors, deterministic reference evaluation, and evaluated pose output.
- **FSM_API** may govern progression, interruption, and completion in a consumer; Gestures does not require it as a dependency.
- **Gesture Provider / MicroBundle** supplies domain-specific physical procedure and interaction anchors.
- **Renderer** chooses observer-relative representation and fidelity.
- **Visualize** performs GPU-facing presentation.
- **raWWar** supplies domain capabilities and authoritative game state.

The package intentionally has no dependency on WPF, Unity, Renderer, a GPU API, or game-specific types. The evaluator linearly interpolates translation and scale and uses quaternion spherical interpolation for rotation. `GestureOfferSelector` filters provider offers against actor capabilities and currently available semantic anchors, returning deterministic eligible candidates and explicit rejection reasons; the consumer still owns intent and final choice. `GesturePlayback` provides a caller-driven single-gesture lifecycle (`Ready`, `Playing`, `Paused`, `Completed`, `Cancelled`); `GestureSequencePlayback` composes a fixed ordered list and transfers leftover time across step boundaries. The starport departure scenario separately validates task dependencies and external clearance evidence. These primitives do not yet form a general branching choreography graph, and they do not resolve anchor transforms or infer physical success. See the [Gesture Evaluation Lifecycle contract](docs/GESTURE_EVALUATION_LIFECYCLE.md) and [provider-offer selection contract](docs/GESTURE_OFFER_SELECTION.md). The [SURPS lock-picking offer fixture](docs/SURPS_LOCK_PICKING_GESTURE_OFFER.md) now exercises the real selector and playback APIs while keeping skill probability and authoritative lock outcomes outside Gestures.

## 🟢 04 See it in a minute

![](docs/assets/dividers/green.svg)

**Experience direction:** the final Pages artifact must launch a full-screen, explorable 3D Motion Studio. The currently published-style HTML/2D labs are legacy evidence surfaces and do not meet the owner's experience requirement. See [the 3D experience contract](docs/IMMERSIVE_MOTION_STUDIO.md). The owner has authorized automatic `development` Pages deployment once the full immersive acceptance gate passes; the current candidate remains blocked because its spatial entrypoint, shared Visualize browser-host integration, and StoryBuilder canonical references are incomplete.

![C#-generated trajectory from GestureEvaluator, with lifecycle coordinated by FSM_API](docs/assets/gesture-motion.svg)

![Crowd response intent schedule serialized from actual CrowdResponseScheduler results](docs/assets/crowd-response-schedule.svg)

This scene is generated by [the C# demonstration](tools/living-demo/Program.cs), not drawn as an independent animation. **FSM_API** moves the demonstration through `Ready → Running → Complete`; `GestureEvaluator` evaluates one real `GestureDefinition` at 49 elapsed-time samples; the SVG path is serialized from those returned `EvaluatedPose` positions; the marker’s heading and size are driven by the evaluated quaternion rotation and scale. The straight segments are intentional: the current evaluator uses linear position interpolation. The browser plays sampled SVG values; it does not execute C# or run FSM_API at display time. The build workflow regenerates the motion, variation, and crowd-response SVGs, validates their XML, and uploads the exact output as a workflow artifact; the checked-in images remain reviewable documentation snapshots. [See how to regenerate the scene](tools/living-demo/README.md). This shows the current evaluator honestly—it is not a rig hierarchy, IK solver, or physics simulation. The [living crowd-response schedule](docs/assets/crowd-response-schedule.svg) exposes stable participant IDs, intent times, selected variants, and intensity values from the real scheduler. The [pose-output benchmark report](docs/POSE_OUTPUT_BENCHMARKS.md) records a benchmark-only prepared-evaluation experiment: exact-output parity is checked before timing, and the 2026-12-12 run measured a 4.7–6.2× faster prepared path at 10,000 agents with no managed allocations in the timed method; this remains a benchmark prototype, not production API. The [Living Motion Documentation standard](docs/LIVING_MOTION_DOCUMENTATION.md) also catalogs the companion [motion-channel plots](docs/assets/gesture-channels.svg) and [target-agnostic motion illustration](docs/assets/gesture-target-agnostic.svg); those companion images distinguish evaluated transform tracks from conceptual joint-limit illustrations. A separate [variation-scene generator](tools/variation-demo/README.md) now serializes seeded experience-profile differences without pretending to model joint-level skill; its generated SVG is validated and uploaded by CI.

For the full scope and honest implementation boundaries, start with the [Gestures domain map](docs/GESTURES_DOMAIN_MAP.md) and its [living conceptual diagram](docs/assets/gestures-domain-map.svg). It separates the implemented evaluator from research prototypes, ecosystem contracts, and responsibilities owned by Physics, Renderer, and Visualize. The diagram is conceptual native SVG; it does not claim GUI.SVG usage or runtime evidence.

For teachers, students, and curious contributors, start with the [Visual Learning Lab](docs/LEARNING_LAB.md): a lesson path through generated motion, transform channels, deterministic variation, intent versus outcome, and reachability—plus small change-it challenges and a reproducible way for learners to report and fix mistakes. Educators can pair it with the [Teacher Guide](docs/TEACHER_GUIDE.md) for a 45-minute class plan, discussion prompts, and a lightweight rubric.

You need the **.NET 10 SDK**. From the repository root:

```bash
dotnet restore TheSingularityWorkshop.Gestures.slnx
dotnet build TheSingularityWorkshop.Gestures.slnx --configuration Release --no-restore
dotnet test TheSingularityWorkshop.Gestures.slnx --configuration Release --no-build
dotnet pack src/TheSingularityWorkshop.Gestures/TheSingularityWorkshop.Gestures.csproj --configuration Release --no-build
```

This is a source-repository verification path, not a claim that the package has been published or that the early evaluator is a complete motion solver. Evaluation is deterministic for the same definition, elapsed time, and variation seed; the tests are the place to verify the guarantees of the current implementation.

- [Forge-Baked Gesture Providers and Actor Choice](docs/FORGE_BAKED_PROVIDER_AND_ACTOR_CHOICE.md) — define provider discovery, actor-perspective filtering, decision ownership, nested procedure baking, and diegetic Forge tooling.
- [Provider and Actor-Choice Executable Fixture](docs/PROVIDER_ACTOR_CHOICE_DEMO.md) — run a deterministic provider-filter/actor-choice prototype that emits a decision SVG and JSON trace from the same records.

## 🟪 05 Available documentation and theory

### Formal theory and academic curriculum

- [The Gestures Motion Studio](docs/GESTURES_MOTION_STUDIO.md) — the living Workshop integration plan connecting Gestures, FSM_API, Physics, Renderer, Visualize, GUI, Learning, Ontology, and MicroBundles into an interactive motion and research environment.

- [General Theory of Procedural Gesture](docs/GENERAL_THEORY_OF_PROCEDURAL_GESTURE.md) — a formal domain definition separating intent, procedure, requested motion, physical realization, observation, and representation; includes temporal and configuration models, stable expression, coordination, proposed software axioms, falsifiable hypotheses, research program, and academic positioning.
- [Gestures Course and Textbook Blueprint](docs/GESTURES_COURSE_AND_TEXTBOOK_BLUEPRINT.md) — a seven-volume textbook architecture and staged foundation, intermediate, advanced, and research curriculum, with mathematics and Physics spines, laboratory standards, assessment, and publication gates.

![](docs/assets/dividers/purple.svg)

- [Architecture](docs/ARCHITECTURE.md) — understand ownership boundaries and how evaluated poses reach the renderer.
- [Coordinated Individuality Theory](docs/COORDINATED_INDIVIDUALITY_THEORY.md) — a textbook-oriented treatment of shared intent, stable individual expression, Physics-authoritative contact consequences, population scaling, observer-relative fidelity, propositions, and laboratory exercises.
- [Data Model](docs/DATA_MODEL.md) — learn the initial keyframe, transform, anchor, and evaluated-output contracts.
- [Articulated Motion Contract Proposal](docs/ARTICULATED_MOTION_CONTRACT_PROPOSAL.md)\n- [Articulated Rig Pose Resolution](docs/ARTICULATED_RIG_POSE.md) — immutable, deterministic parent-to-world pose snapshots for Renderer consumers. — separate joint, contact, breakage, and tool-constraint responsibilities before implementing them.
- [Articulated Topologies SVG](docs/assets/gesture-articulated-topologies.svg) — visual taxonomy of rig-neutral articulated mechanisms.
- [Determinism](docs/DETERMINISM.md) — understand what stable evaluation means and which inputs determine the result.
- [Motion Equation Exploration](docs/MOTION_EQUATION_EXPLORATION.md) — explore the candidate force, inertia, spring, damping, easing, and training-variance model. This is exploratory mathematics, not a frozen package contract.
- [Motion Model Experiment Plan](docs/MOTION_MODEL_EXPERIMENT_PLAN.md) — compare candidate models, analytic damping-response curves, interpretable parameter ranges, and measurable experiments before choosing an implementation.
- [Motion Contribution Catalogue](docs/MOTION_CONTRIBUTION_CATALOGUE.md) — contract proposed motion terms by state, units, reference frame, activation, numerical behavior, and tests.
- [Scalar Spring-Damper Reference](docs/SCALAR_SPRING_DAMPER_REFERENCE.md) — a bounded scalar tracking model with explicit state, units, timestep, and output semantics.
- [Motion Response Comparison](docs/MOTION_RESPONSE_COMPARISON.md) — compare direct kinematic tracking and spring-damper response without conflating them.
- [Gesture Phase Synchronization](docs/GESTURE_PHASE_SYNCHRONIZATION.md) — measure host-supplied participant phase concentration without claiming coupling, locking, or physical success.
- [Gesture Experience Profiles](docs/GESTURE_EXPERIENCE_PROFILES.md) — express stable skill/context parameter ranges without per-frame random noise.
- [Living Motion Documentation](docs/LIVING_MOTION_DOCUMENTATION.md) — keep SVGs grounded in real evaluator output and label conceptual overlays separately.
- [Speech Scene and Soldier Population](docs/SPEECH_SCENE_POPULATION.md) — organize the moniker-to-balcony speech scene, advisor choreography, responsive city-scale soldiers, distance-aware cheering, public-screen echoes, event-horizon tiers, ownership boundaries, and measurable build order.
- [Singularity Studios Gesture Plan](docs/SINGULARITY_STUDIOS_GESTURE_PLAN.md) — define reusable performer, crew, camera, and equipment procedures for a data-driven filming studio, with a WebPageLLM handoff and a testable first-take vertical slice.
- [Deterministic Crowd-Response Scheduling](docs/CROWD_RESPONSE_SCHEDULING.md) — the CPU intent scheduler, versioned stable variation, intent versus acoustic timing, passing CI reference tests, and generated living-SVG evidence. Acoustic arrival and population-scale behavior remain separate work.
- [Extremus Crowd Baking](docs/EXTREMUS_CROWD_BAKING.md) — proposed deterministic source-atlas → population-profile → baked-representation pipeline, with starport fixtures, seed/replay guarantees, provenance, LOD continuity, and explicit renderer/physics ownership. The bake and impostor renderer are not implemented yet.
- [Gesture Playback Semantics](docs/GESTURE_PLAYBACK_SEMANTICS.md) — define deterministic seeking, stepping, interruption, and replay boundaries.
- [Inverse Kinematics Theory](docs/INVERSE_KINEMATICS_THEORY.md) — distinguish reachable targets, constraints, and solver responsibilities.
- [Planar Kinematics Reference](docs/PLANAR_KINEMATICS_REFERENCE.md) — establish a bounded 2D kinematics vocabulary.
- [Stateful IK Theory](docs/STATEFUL_IK_THEORY.md) — explain stateful joint/contact response as a prototype direction.
- [Stateful IK Prototype](docs/STATEFUL_IK_PROTOTYPE.md) — inspect retained hinges, incremental planar hierarchy updates, contact-observation handoff, tests, and the explicit non-physics boundary.
- [Environment-Defined Gesture Vocabulary](docs/ENVIRONMENT_DEFINED_GESTURE_VOCABULARY.md) — describe environment-acceptable procedures without assuming every actor shares one movement style.
- [Singularity Arena Performance Scenario](docs/SINGULARITY_ARENA_PERFORMANCE_SCENARIO.md) — preserve the concert/karaoke scenario and its event, audience, and ownership boundaries.
- [VR Magic Spellcasting Scenario](docs/MAGIC_SPELLCASTING_SCENARIO.md) — document evaluator-backed reach, channel, arc, and weave acceptance fixtures without claiming live VR integration.
- [Starport Crew Routing](docs/STARPORT_CREW_ROUTING_SCENARIO.md) — document role-based departure choreography and readiness gates.
- [Vehicle Boarding Gesture](docs/VEHICLE_BOARDING_GESTURE.md) and [Soldier Movement Gesture](docs/SOLDIER_MOVEMENT_GESTURE.md) — domain-specific examples and their current limitations.
- [Renderer Pose Handoff Proposal](docs/RENDERER_POSE_HANDOFF_PROPOSAL.md) — define the proposed boundary between evaluated poses and presentation.
- [Golden Vectors](docs/GESTURE_GOLDEN_VECTORS.md) — record fixed-input expectations for independent evaluators.
- [Skill Distribution Demo](docs/SKILL_DISTRIBUTION_DEMO.md) — read the model and [open the standalone demonstration](docs/skill-distribution-demo.html).
- [Roadmap](docs/ROADMAP.md) — see what is implemented, proposed, and still open.
- [Research Roadmap Archive](docs/ROADMAP_RESEARCH_ARCHIVE.md) — preserve planar IK, articulated-target, movement-course, scalar motion-law, crowd-flow, skill-distribution, concert, martial-arts, and VR magic research checklists as dated historical snapshots.
- [Starport Departure Experience](docs/STARPORT_DEPARTURE_EXPERIENCE.md) — inspect the first multi-role departure choreography, explicit readiness gates, failure paths, and WebPageLLM handoff.

## 🟨 Visual theory gallery

Each instructional SVG carries an in-artwork provenance label. See the [SVG provenance and technology-label standard](docs/SVG_PROVENANCE_STANDARD.md) for how we distinguish conceptual maps, research models, and generated evidence—and how we explicitly identify whether GUI.SVG and other Workshop technologies were actually used.

![Living conceptual map of the candidate motion equation, its terms, target tracking, and stable individual parameter ranges](docs/assets/motion-equation-map.svg)

![Living timeline diagram of the stateless evaluator input, sampled pose output, completion boundary, and caller-owned lifecycle](docs/assets/gesture-evaluation-lifecycle.svg)


![](docs/assets/dividers/star-gold.svg)

These illustrations are design references. They do not imply that the current CPU evaluator implements hierarchy composition, inverse kinematics, or a physical contact solver.

![Animation model comparison](docs/assets/animation-models.svg)

![Inverse kinematics intuition](docs/assets/ik-intuition.svg)

![Inverse kinematics reachability](docs/assets/ik-reachability.svg)

![Stateful joint hierarchy concept](docs/assets/stateful-ik-hierarchy.svg)

![Stable skill-distribution concept](docs/assets/skill-distribution-concept.svg)

Skill is more than a scalar rating: the deterministic sample model separates ideal-pose error, movement variance, and outcome spread. The [interactive browser demo](docs/skill-distribution-demo.html) exposes the seeded comparison; it is illustrative data, not physical validation.

## 🩵 Design guarantees and boundaries

![](docs/assets/dividers/teal.svg)

- Keyframe times are normalized to [0, 1] and strictly increasing.
- Evaluation is deterministic for the same definition, elapsed time, and variation seed.
- Individualization is bounded and derived from stable identity; it is not per-frame random noise.
- Evaluated pose data is an output projection, not authoritative movement or collision state.
- The CPU evaluator is the reference implementation against which later GPU evaluators can be tested.
- The initial transform representation uses System.Numerics, not host-engine types.

## 🟣 Release discipline

![](docs/assets/dividers/violet.svg)

CI builds, tests, and packs the library as an artifact. NuGet publication is deliberately disabled. Publishing requires explicit maintainer approval, a reviewed version increment, API and dependency review, and successful validation of the actual package artifact.

---

<p align="center"><em>The Singularity Workshop — edify, not mystify.</em></p>

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
