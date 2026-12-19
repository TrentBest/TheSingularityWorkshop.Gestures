# Roadmap

Historical research detail from the planar IK reference branch is preserved in the [research roadmap archive](ROADMAP_RESEARCH_ARCHIVE.md); this file remains the current status summary.

See [Domain Completion Criteria](DOMAIN_COMPLETION_CRITERIA.md) for the explicit gates required before claiming the Gestures domain is complete.

## Milestone 0 — Reference contract (current)

- [x] Engine-neutral .NET 10 library (matches the current project target framework).
- [x] Validated normalized keyframes and named anchors.
- [x] CPU interpolation for position, rotation, and scale.
- [x] Deterministic bounded speed and root-offset variation.
- [x] Unit tests for core invariants and repeatability.
- [x] Document evaluator timing boundaries and caller-owned lifecycle responsibilities; test negative time, invalid timing inputs, endpoint clamping, and completion.
- [x] Fixed-input deterministic reference vectors and documented numerical tolerances.
- [x] CI build/test/pack artifact; NuGet publishing disabled.
- [ ] Confirm CI is green on the initial pull request.
- [ ] Review public API names and package metadata before alpha publication.

## Motion response reference track

- [x] Define a bounded scalar spring-damper tracking reference with explicit units, stable inputs, and deterministic fixed-step semantics.
- [x] Compare direct kinematic interpolation with spring-damper response as distinct behavior models.
- [x] Define experience-profile ranges as stable per-entity parameters rather than per-frame randomization.
- [ ] Validate response envelopes and stability across declared timestep/parameter ranges before considering broader integration.
- [ ] Connect any future articulated response to Physics-owned achieved state and contact evidence; do not claim a general physics solver in Gestures.

## Gesture ecosystem: coordinated activities and population execution

- [x] Publish a textbook-oriented theory of coordinated individuality, including stable expression, Physics-authoritative contact consequences, observer-relative fidelity, scale-aware workloads, falsifiable propositions, and classroom labs in [Coordinated Individuality Theory](COORDINATED_INDIVIDUALITY_THEORY.md); the equations are reference models unless explicitly identified as implemented APIs.
- [ ] Build and benchmark the raWWar marching vertical slice: one shared cadence, stable per-soldier expression, 1k/10k/100k staged workloads, and local contact/recovery evidence. Do not claim 100k performance or full physical simulation until measured.
- [x] Document that crowds are both consumers of Gestures and workloads that drive reusable system capabilities in [The Gestures Ecosystem](MULTI_PARTICIPANT_CHOREOGRAPHY.md).
- [x] Add a deterministic, observation-only phase-concentration measurement for host-supplied participant phases in [Gesture Phase Synchronization](GESTURE_PHASE_SYNCHRONIZATION.md); this measures one snapshot and does not claim phase locking or entrainment.
- [ ] Establish scalar reference workloads and measured baselines for one performer, paired activity, party-sized population, and staged large populations.
- [ ] Define the smallest versioned activity/session/participant/role/shared-clock contract from concrete fixtures rather than designing a universal framework in advance.
- [ ] Implement a two-person dance reference fixture with beat alignment, partner relationships, bounded variation, interruption, and deterministic replay.
- [ ] Demonstrate overlapping party activities and explicit waiting/blocked transitions using the same core only where semantics genuinely match.
- [ ] Validate task dependencies and achieved-state gates separately from social/choreographic timing and physical outcomes.
- [ ] Evaluate a population batch path for compatible work; prove per-identity determinism and scalar-reference parity before claiming a performance improvement.
- [x] Capture the non-humanoid capability-query, registration-pose, rig-validation, and compatible-cohort design in [Non-Humanoid Gesture Discovery and Batch Registration](NON_HUMANOID_GESTURE_DISCOVERY_AND_BATCH_REGISTRATION.md); this is a design document, not an implemented registration API.
- [x] Add deterministic target-profile discovery with query-local result indices, stable provider/offer/version identity, capability filtering, and tests; this is discovery metadata, not concrete rig registration.
- [ ] Request a registration-pose contract independently of any action Gesture, then validate and register concrete target instances through host-owned adapters.
- [ ] Validate and register concrete quadruped and bird/segmented rigs through host-owned adapters; report incompatible or ambiguous mappings explicitly.
- [ ] Measure update cadence tiers, shared-input reuse, allocations, per-entity bytes, and total CPU cost; keep batching an execution capability rather than a crowd-specific behavior policy.
- [ ] Build a small end-to-end place/attention/continuity proof: stimulus-aware passersby, a gated building-to-sidewalk transition, a persistent purchase/carry outcome, and a later care-related decision. Keep agent goals/economy/persistence outside Gestures core and generate evidence from actual records.
- [ ] Compare local, street, and distant-agent cadence tiers; treat execution cohorts as temporary compatible-work batches, not permanent social groups, and verify identity/outcome parity as agents change places.

## Forge-baked providers and actor choice

- [x] Specify the ownership boundary between environment-provided capabilities, actor-owned intent/selection, Forge compilation, procedure execution, and authoritative outcomes in [Forge-Baked Gesture Providers and Actor Choice](FORGE_BAKED_PROVIDER_AND_ACTOR_CHOICE.md).
- [x] Add a tool-local deterministic pet-store provider/actor-choice prototype that emits inspectable decision records, rejection reasons, nested-step trace, SVG, and JSON; see [Provider and Actor-Choice Executable Fixture](PROVIDER_ACTOR_CHOICE_DEMO.md). This validates the demonstration shape, not the final provider schema or a real world simulation.
- [ ] Define the smallest versioned provider/capability/procedure authoring contract from the pet-store vertical slice, including target/anchor binding, preconditions, authoritative outcomes, failure, and interruption semantics.
- [ ] Prototype Forge validation/baking for reference resolution, nested procedure graphs, cycles, typed parameters, and runtime lookup indexes.
- [ ] Implement deterministic actor-perspective candidate filtering with explainable exclusion reasons; keep needs, goals, memory, and selection policy outside provider definitions.
- [ ] Produce an execution trace and living SVG from actual baked plans, actor decisions, and authoritative outcome records.
- [ ] Measure compiled artifact size, lookup/scoring cost, active actor state bytes, allocations, and scalar/batched parity before optimizing population execution.

## Crowd-flow reference track

- [x] Add experience-authored gates/routes with validated IDs and host-local waypoints.
- [x] Define individual/group × unhurried/hurried intent profiles and lifecycle state vocabulary.
- [x] Document the ownership boundary and explicitly mark crowd solving as future work.
- [ ] Implement a deterministic CPU reference stepper with per-agent state, yielding/local avoidance, and group cohesion.
- [ ] Test route following, crowded bottlenecks, group arrival, and deterministic replay before any population-scale claims.

## Milestone 1 — Real domain examples

- [ ] Add a CPU-testable vehicle intent-versus-achieved-state reference fixture for flight-simulation consumers; keep vehicle dynamics and authoritative state outside Gestures. Scope: [Vehicle Intent vs. Achieved State](VEHICLE_INTENT_VS_ACHIEVED_STATE.md).

- [ ] Add an illustrative soldier movement Gesture with a rig-independent sample rig.
- [x] Add a first provider-owned starport departure task graph with role branching, ground-crew return, access sealing, manifest verification, and explicit clearance/departure gates.
- [x] Add three CPU-evaluable starport pose-sequence fixtures for ramp boarding, service-umbilical handling, and cover handling, with provider-owned semantic anchors.
- [ ] Turn those initial pose fixtures into provider-validated procedures using resolved boarding, hose, cover, landing-gear, and station anchors; add articulated/contact-aware outcomes.
- [ ] Specify procedure-coordinator behavior for interruption, reversal, pause/resume, re-entry, and control handoff without owning the consumer's FSM.
- [ ] Decide whether timing curves belong in the definition or remain a caller policy.

## Starport vertical slice

- [x] Validate the departure task DAG and reject duplicate IDs, unknown dependencies, and cycles.
- [x] Evaluate ready/blocked tasks from host-supplied outcomes and gate clearance on explicit crew/equipment/access/manifest evidence.
- [x] Test role branching, failed-ground-task blocking, missing readiness evidence, and ATC clearance ordering.
- [ ] Implement the deterministic fixed-step crowd solver needed for approach routes, queues, bottlenecks, yielding, and replay.
- [ ] Add executable boarding and ground-service Gestures with provider-owned anchors and failure recovery.
- [ ] Connect host/Physics observations for contact, connector release, cover security, obstruction, and door sealing.
- [ ] Demonstrate success plus injected failure/recovery in a consumer; keep the WebPage experience a clearly labeled reference until it consumes authoritative evidence.

## Speech scene and city-scale population vertical slice

- [x] Record the moniker-to-balcony narrative, advisor beats, public-screen echo, crowd recognition wave, and ownership boundaries in [Speech Scene and Soldier Population](SPEECH_SCENE_POPULATION.md).
- [x] Add an explicitly conceptual animated SVG to explain the intended scene and event-horizon representation tiers; do not mislabel it as runtime evidence.
- [x] Include the conceptual speech-scene SVG in CI XML parsing and whitespace checks; this validates file hygiene, not runtime behavior.
- [x] Specify deterministic crowd-response inputs, timing separation, stable identity variation, replay semantics, test gates, and living-SVG evidence requirements in [Deterministic Crowd-Response Scheduling](CROWD_RESPONSE_SCHEDULING.md).
- [x] Add the first pure deterministic CPU crowd-response scheduler with per-participant intent output, stable bounded variation, and a version-pinned hash/mapping contract.
- [x] Verify scheduler reference-vector, replay, order-independence, bounds, invalid-input, and overflow tests in CI.
- [ ] Implement and test the advisor salute/address procedure with explicit progress, interruption, and completion semantics.
- [ ] Implement and test shoulder-contact / guided-threshold choreography against provider-supplied anchors; keep physical contact outcomes with the host/Physics.
- [ ] Prototype distance-aware cheer arrival using source/listener distance and a documented sound-speed approximation or authoritative acoustic result.
- [ ] Demonstrate a public-screen echo driven by the same player action/timebase with explicit display latency.
- [ ] Prototype observer-relative representation tiers with hysteresis and no identity/gesture reset on tier transitions.
- [x] Generate and validate a living SVG from actual scheduler output in CI; keep concept art separate from runtime evidence.
- [ ] Profile staged population sizes; record CPU cost, upload bytes, GPU time, and visible representation count before making scale claims.


## Singularity Studios provider track

- [x] Document the proposed ownership boundary and [Gestures procedure plan](SINGULARITY_STUDIOS_GESTURE_PLAN.md).
- [x] Publish a matching [WebPageLLM integration handoff](https://github.com/TrentBest/WebPage/blob/development/docs/integrations/SINGULARITY_STUDIOS_WEBPAGELLM_HANDOFF.md) on WebPage development.
- [x] Publish the [AnyApp desktop consumer handoff](https://github.com/TrentBest/AnyApp/blob/development/docs/integrations/SINGULARITY_STUDIOS_ANYAPP_HANDOFF.md) and cross-link the host briefs.
- [x] Inspect the current WebPage host page/project dependencies and AnyApp manifest, runtime composition, catalog, and desktop proof boundaries before proposing a shared contract.
- [x] Publish a repository-specific [FSM_COS LLM handoff](TheSingularityWorkshop.FSM_COS_LLM.md) requesting the real manifest-import, bundle identity, catalog, and configuration-source contract before authoring runtime files.
- [ ] Agree on a versioned provider-owned stage/take fixture and consumer boundary; the host briefs are coordination proposals, not a finalized API.
- [ ] Define provider-owned stage/rig anchors and a reusable 30-second take fixture.
- [ ] Add test-backed performer and camera/equipment procedure examples using existing engine-neutral contracts; do not claim physical outcomes without host/Physics observations.
- [ ] Generate a living timeline/overhead SVG from actual procedure outputs and task schedule data.
- [ ] Validate anchor rebinding, blocked-path reporting, deterministic replay, and task gates before expanding to large indoor battle stages.

## Milestone 2 — Rig and constraints

- [ ] Define optional hierarchy metadata without requiring a universal humanoid skeleton.
- [ ] Evaluate root-motion extraction versus root presentation offset.
- [ ] Define attachment/anchor resolution expectations for consumers.
- [ ] Investigate IK and constraints as optional capabilities, not mandatory core dependencies.
- [ ] Add serialization only after the model and compatibility policy stabilize.

## Milestone 3 — Renderer and GPU validation

- [ ] Agree on a narrow evaluated-pose interchange contract with Renderer.
- [ ] Produce CPU reference outputs for representative gestures and population sizes.
- [ ] Prototype GPU evaluation behind Visualize/backend-specific code.
- [ ] Compare CPU and GPU results, memory traffic, dispatch cost, and event-horizon fidelity.
- [ ] Evaluate compact textures against structured/storage buffers using measured workloads.

## Release gate

Before publishing: CI build, tests, and package artifact must pass; public API and warning review must complete; dependencies and package contents must be audited; version increment must be reviewed; README and XML API documentation must be accurate; and the maintainer must explicitly authorize publication.

A green build alone does not mean the Gesture schema is frozen or that GPU parity has been demonstrated.


## General motion domain and divergent rigs

Gestures is the reusable domain of motion: anything that moves. The architecture must accommodate segmented/continuous articulation (including the earlier snake-rig proof), quadrupeds, winged creatures, humanoids, mechanisms, vehicles and coordinated populations without requiring one skeleton schema or one solver. The new [Motion Domain and Divergent Rigs](MOTION_DOMAIN_AND_DIVERGENT_RIGS.md) document distinguishes reusable motion description/evaluation/response from consumer-owned intent and Physics-owned physical consequences.

- [ ] Inventory existing snake, cat/quadruped, humanoid, articulated-mechanism, planar-armature, motion-response and population fixtures; record exact source/test evidence and capability gaps.
- [ ] Preserve the simple snake rig as a segmented-articulation reference; document its actual transform topology, travelling-wave/segment behavior, limits and tests before extending it.
- [ ] Define a narrow target-topology/registration/mapping contract from actual divergent fixtures; keep registration pose separate from action procedures and do not introduce a universal humanoid rig.
- [ ] Validate trajectory and phase evaluation for segmented, limb-based and mechanical targets against deterministic scalar references.
- [ ] Validate response models and optional articulation/constraint layers independently; do not present scalar spring-damper or planar prototypes as general coupled physics/3D IK.
- [ ] Establish cross-domain evidence: requested motion, mapped target output, host/Physics observations and Renderer presentation remain separately inspectable.
- [ ] Coordinate a Motion Observatory/Foundry Pages destination with StoryBuilder, showing snake wave, rabbit bound, soldier procedure, mechanism articulation and population coordination from evidence-backed exhibits.

Rabbit and soldier remain important consumer vertical slices, not the definition or boundary of the Gestures domain. See [Rabbit and Soldier Consumer Vertical Slices](RABBIT_AND_SOLDIER_CONSUMER_VERTICAL_SLICES.md).

## Rabbit and soldier consumer vertical slices

- [ ] Validate a consumer-owned rabbit transform mapping against the actual SingularityBunnies model; report missing/ambiguous roles rather than silently retargeting.
- [ ] Implement deterministic rabbit rest/crouch and listening procedures, including independently evaluated left/right ear response.
- [ ] Implement and test one rabbit-specific gather → hindlimb launch → airborne tuck → forepaw-first contact request → hindquarter follow-through → settle cycle.
- [ ] Verify rabbit phase continuity, bounded excursions, stable identity-derived variation, replay, population order independence, and compact observer-tier projection.
- [ ] Keep FSM_API authoritative for rabbit/per-part state and Physics authoritative for contact, impulses, balance, and achieved motion.
- [ ] Extend the existing soldier tactical-advance fixture into a small procedure example with explicit phases and supported interruption boundaries; preserve raWWar ownership of intent, formation, tactical rules, and consequences.
- [ ] Compare the two consumer adapters and extract only proven shared procedure/evaluation concepts; do not freeze a universal skeleton schema.
- [ ] Generate Motion Studio exhibits from actual evaluator outputs and test evidence; label conceptual/synthetic/planned artifacts accurately.
- [ ] Coordinate StoryBuilder-owned destination, route, scene and beat identities through the shared authored-scene contract; keep narrative canon out of Gestures.
- [ ] Validate the full-screen 3D Pages artifact and CiAi readiness gates. Deployment remains separately owner-authorized.

See [Rabbit and Soldier Consumer Vertical Slices](RABBIT_AND_SOLDIER_CONSUMER_VERTICAL_SLICES.md) for ownership, procedure vocabulary, test expectations, and acceptance order.
