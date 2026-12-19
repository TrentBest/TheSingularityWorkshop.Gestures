# Implementation and documentation matrix

**Scope:** current Gestures development source tree. This matrix is an editorial/traceability inventory, not a completeness claim. Source is authoritative for implementation. Update this file when public types, major behaviors, tests, or evidence surfaces change.

| Domain area | Source anchor | Authoritative documentation | Verification / evidence | Status and boundary |
|---|---|---|---|---|
| Procedure definition and deterministic evaluation | GestureDefinition, GestureKeyframe, GestureEvaluator, PoseTransform, EvaluatedPose | [Data Model](DATA_MODEL.md), [General Theory](GENERAL_THEORY_OF_PROCEDURAL_GESTURE.md), [Living Motion](LIVING_MOTION_DOCUMENTATION.md) | Gesture evaluator unit tests and golden vectors | Implemented CPU reference; no renderer or physics authority |\n| Per-point motion trace sampling | GestureMotionTraceSampler, GestureMotionTrace, GestureTransformTrack, GestureTracePoint, EvaluatedPose.TransformProgress | [Gesture Motion Traces](GESTURE_MOTION_TRACES.md), [Data Model](DATA_MODEL.md), [Consumer Quickstart](CONSUMER_QUICKSTART.md) | GestureMotionTraceSamplerTests | Implemented bounded deterministic local-pose sampling; renderer trails/ghosts, analytic curve families, rig hierarchy composition, and Physics outcomes remain separate work |
| External consumer entry point | GestureDefinition, GestureKeyframe, GestureEvaluator, GesturePlayback, GestureTargetDiscovery, GestureOfferSelector, GestureActionProcedure | [Consumer Quickstart](CONSUMER_QUICKSTART.md), [Data Model](DATA_MODEL.md), [Evaluation Lifecycle](GESTURE_EVALUATION_LIFECYCLE.md) | Evaluator, playback, discovery, selector, and action-definition tests | Source-backed .NET 10 usage path; does not imply rig mapping, live input synchronization, authorization, or physical outcome authority |
| Stable variation and profiles | GestureVariation, GestureVariationSample, GestureTrackVariationProfile, GestureTrackVariationRange, GestureExperienceProfile, GestureEvaluator | [Seeded Experience Profiles](GESTURE_EXPERIENCE_PROFILES.md), [Adaptive Gesture Guidance](ADAPTIVE_GESTURE_GUIDANCE.md), [Coordinated Individuality](COORDINATED_INDIVIDUALITY_THEORY.md) | Variation/profile tests and rabbit identity-order tests in the consumer adapter | Bounded speed, root lateral, and stable per-transform translation-amplitude channels; no joint dynamics or frame-rerolled noise |
| Playback and sequence lifecycle | GesturePlayback, GestureSequencePlayback | [Evaluation Lifecycle](GESTURE_EVALUATION_LIFECYCLE.md), [Playback Semantics](GESTURE_PLAYBACK_SEMANTICS.md) | Playback/sequence tests | Caller-driven foundation; document absent looping/blending/branching behavior |
| Offers, provider selection, actor capability filtering | GestureOfferSelector and provider contracts | [Gesture Offer Selection](GESTURE_OFFER_SELECTION.md), [Provider/Actor Choice](FORGE_BAKED_PROVIDER_AND_ACTOR_CHOICE.md) | Selector and composition tests | Deterministic filtering; not universal intent ranking or world-anchor resolution |
| Activity definitions and patch proposals | ActivityDefinition, ActivityDefinitionPatch and builders | [Activity Ontology and Fluent Authoring](ACTIVITY_ONTOLOGY_AND_FLUENT_AUTHORING.md) | Activity definition/patch tests | Definition and optimistic proposal foundation; not a general live-session patch engine |
| Spatial affordance evaluation | SpatialAffordanceDefinition, SpatialAffordanceEvaluator, SpatialAffordanceEvaluation | [Spatial Affordance Evaluation](SPATIAL_AFFORDANCE_EVALUATION.md), [Adaptive Gesture Guidance](ADAPTIVE_GESTURE_GUIDANCE.md) | Spatial affordance unit tests | Deterministic acceptance evaluation; not input acquisition or ghost rendering |
| Planar kinematics and stateful joints | PlanarKinematics, StatefulHinge, StatefulJointNode, StatefulPlanarArmature, IK controllers | [Planar Kinematics](PLANAR_KINEMATICS_REFERENCE.md), [Stateful IK Theory](STATEFUL_IK_THEORY.md), [Stateful Planar Armature](STATEFUL_PLANAR_ARMATURE.md) | Research prototype tests and benchmarks | Research prototypes; not a production general 3D IK solver |
| Contact and recovery | ContactObservation, recovery policy/selection | [Physics Motion Handoff](PHYSICS_MOTION_HANDOFF.md), [Physics MicroBundle Arbitration](PHYSICS_MICROBUNDLE_ARBITRATION.md) | Contact/recovery tests | Assessment/policy seam; Physics owns authoritative forces and outcomes |
| Crowd traversal, scheduling, and cohesion | CrowdFlowScenario, CrowdTraversalAgent, CrowdTraversalStepper, ICrowdTraversalEnvironment, CrowdResponseScheduler, MarchingCohesionProgression | [Crowd Flow Reference](CROWD_FLOW_REFERENCE.md), [Crowd Response Scheduling](CROWD_RESPONSE_SCHEDULING.md), [Marching Orders](MARCHING_ORDERS_AND_COHORT_SCALE.md) | CrowdTraversalStepperTests, scheduler/cohesion tests and generated schedule SVG | Deterministic CPU route-following reference with per-agent state, host segment-clear query, yielding/rejoining, exit completion, and bounded group-centering; no pathfinding, geometric local avoidance, queues, collision/physics, or population-scale proof |
| Population baking | ExtremusCrowdBaker | [Extremus Crowd Baking](EXTREMUS_CROWD_BAKING.md) | Baker tests/benchmark evidence | CPU reference placement/assignment; not navigation, collision, pose baking, or LOD |
| Gesture observations | GestureObservationEvent | [Multi-Participant Choreography](MULTI_PARTICIPANT_CHOREOGRAPHY.md) | Observation-event tests | Event data only; no event bus or universal social/perception engine |
| MicroBundle adapters | src/TheSingularityWorkshop.Gestures.MicroBundles | [MicroBundle Composition](GESTURE_MICROBUNDLE_COMPOSITION.md) | Adapter and composition integration tests | Uses declared MicroBundleDomain/FSM_COS boundaries; no ownership of composition kernel |
| Articulated creature procedures | RabbitGestureCatalog, CanidGestureCatalog, rabbit/canid/feline tests | [Rabbit Gesture Catalog](RABBIT_ARTICULATED_GESTURE_FIXTURE.md), [Canid Gesture Catalog](CANID_GESTURE_CATALOG.md), [Feline Fixture](FELINE_ARTICULATED_GESTURE_FIXTURE.md), [Divergent Rigs](MOTION_DOMAIN_AND_DIVERGENT_RIGS.md) | Rabbit and canid catalog tests plus Bunnies native adapter tests | Reusable rabbit rest/listen/sniff/graze/groom/startle/hop/flee/dig procedures; fox stride and dog rest reference fixtures; not animal decision engines, canonical armatures, hierarchy composition, production gait, browser integration, or Physics-backed excavation |
| Soldier movement procedures | SoldierGestureCatalog, SoldierGestureCatalogTests | [Soldier Movement Gesture Catalog](SOLDIER_MOVEMENT_GESTURE.md), [Rabbit/Soldier Vertical Slices](RABBIT_AND_SOLDIER_CONSUMER_VERTICAL_SLICES.md) | Soldier catalog and legacy tactical-advance/cohort tests | Reusable advance/march/halt/salute procedures; not tactical intent, formation solver, qualification, or physical outcomes |
| Documentation and visual evidence | docs/assets, documentation source generators/tools where present | [Legacy Evidence Page](index.html), [SVG Provenance](SVG_PROVENANCE_STANDARD.md), [Documentation Index](DOCUMENTATION_INDEX.md) | Relevant workflow validation and generator tests | Per-asset provenance varies; conceptual visuals must remain labelled |

## UML and use-case coverage

FSM_COS's standard calls for source-linked per-type pages, target-centered UML neighborhoods, sequence/activity/state views, and actor-goal use cases where applicable. Gestures has a substantial hand-authored domain map and source documentation, but this matrix does **not** certify repository-wide per-type UML or automated coverage.

| View family | Current state | Next honest action |
|---|---|---|
| Domain and architecture maps | Present | Keep synchronized with source and ownership boundaries |
| Per-type contract pages and companion UML | Partial / not yet audited exhaustively | Inventory all declared types and generate or author source-backed pages incrementally |
| Sequence diagrams | Selected workflows documented | Add diagrams for high-value provider/evaluation/playback and handoff workflows |
| Activity/control-flow diagrams | Selected algorithms documented | Cover nontrivial branches, failures, and recovery paths |
| State/lifecycle diagrams | Playback and selected stateful prototypes documented | Keep state transitions and owner responsibilities explicit |
| Use cases | Scenario documents present | Normalize actor, goal, trigger, outcomes, alternatives, and evidence |
| Data lineage / dependency maps | Partial | Track source, tests, package references, generated artifacts, and evidence provenance |
| CI completeness gate | Not claimed repository-wide | Add coverage checks only after inventory and generation scope are source-grounded |

## Evidence labels

- **Implemented:** source exists and relevant tests exercise the contract.
- **Research prototype:** executable/test-backed exploration, not a production general-purpose guarantee.
- **Conceptual/proposed:** architecture or experience direction not yet implemented.
- **Planned:** identified work with no current implementation claim.
- **Verified:** a named exact-commit workflow or reproducible command passed.
- **Source-checked:** inspected against a named source revision but not executed.

Do not infer that a green solution build verifies every browser, GPU, device, population, or external integration path.
