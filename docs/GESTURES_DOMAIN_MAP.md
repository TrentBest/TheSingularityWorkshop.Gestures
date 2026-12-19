# The domain Gestures solves

> **Purpose:** make physical procedures reusable, deterministic, inspectable data—then show the reader what the data means through living, evidence-labelled documentation.

![Concept map of the Gestures domain, showing reusable procedures, evaluation, coordination, population work, and consumer-owned realization](assets/gestures-domain-map.svg)

**Read the map correctly:** it is a conceptual domain map, not a runtime trace. Its labels distinguish the reference behavior already implemented, test-backed research prototypes, ecosystem contracts, and future work. The diagram is authored as native SVG; **GUI.SVG is not used**. See [SVG provenance and technology labels](SVG_PROVENANCE_STANDARD.md).

## The central problem

Many systems need an entity to perform a physical procedure: a person boards a vehicle, a crew member closes a hatch, a tool operates a mechanism, a soldier reacts to an order, or several participants coordinate around a shared event.

Gestures models the *procedure* separately from the entity, world, and presentation:

- **What should happen:** a reusable, versioned motion/procedure definition, with keyframes, named transforms, anchors, timing, and optional constraints.
- **How it is evaluated:** sample the procedure at a declared time and identity; return data that a consumer can inspect or present.
- **How individuals differ:** derive stable, bounded variation from identity and context, not fresh random noise on every frame.
- **How actions relate:** compose phases, roles, prerequisites, synchronization cues, interruptions, and observations where the application requires them.
- **How large workloads scale:** identify compatible work that can share inputs, scheduling, or execution while preserving each participant's identity and result.
- **What actually happened:** keep intended motion distinct from physical outcome, contact, completion, and observed success.

A Gesture is therefore neither just a baked animation clip nor a physics solver. It is a reusable description of a physical procedure and the data-evaluation capabilities around it. For the expanded direction—guided hand/foot placement, synchronized interaction timing, articulated motion channels, skill-conditioned accuracy, and the Physics/material handoff—see [From Gesture Procedure to Physical Action](PROCEDURE_TO_PHYSICAL_ACTION.md). For player-facing, difficulty-aware ghost affordances across learned combat, archery and elemental weaving, see [Adaptive Gesture Guidance](ADAPTIVE_GESTURE_GUIDANCE.md). Both documents explicitly separate current evaluator guarantees from proposed runtime capabilities.

## Capability map and evidence boundaries

| Domain | Responsibility | Current evidence / boundary |
|---|---|---|
| Procedure data and reference evaluation | Sample named transform keyframes over normalized progress; interpolate translation and scale linearly and rotation with quaternion spherical interpolation | **Implemented reference baseline.** See [Living Motion Documentation](LIVING_MOTION_DOCUMENTATION.md) and the generated [motion trajectory](assets/gesture-motion.svg). |
| Provider offers and actor-relative filtering | Compare declared actor-capability and semantic-anchor requirements against caller-supplied context; return deterministic eligible candidates and explicit missing-requirement reasons | **Implemented and test-backed.** `GestureOfferSelector` filters but does not rank by intent, resolve anchor transforms, or choose for the actor. See [provider-offer selection](GESTURE_OFFER_SELECTION.md). |
| Motion channels and identity | Expose evaluated channels and stable, bounded variation | **Partly implemented.** The experience-profile sampler currently bounds speed and root lateral offset; it does not yet model joint-level competence. See [variation scene generator](../tools/variation-demo/README.md). |
| Lifecycle and progression | Define evaluation time boundaries and explicitly coordinate one gesture's start, pause/resume, completion, and cancellation | **Implemented coordinator foundation.** `GesturePlayback` owns one caller-driven session; `GestureSequencePlayback` runs a fixed ordered sequence and transfers leftover time across boundaries. Looping, reversal, blending, branching, anchor resolution, and prerequisite evaluation remain absent. See [lifecycle contract](GESTURE_EVALUATION_LIFECYCLE.md). |
| Kinematics and articulated motion | Solve constrained movement through joints, hinges, and hierarchies | **Research prototypes.** Planar kinematics, speed-limited hinges, and stateful joint hierarchies are experiments, not a production-ready general IK solver. |
| Contact, failure, and recovery | Consume contact observations and choose recovery policy without confusing intent with achieved movement | **Research prototypes / boundary.** Physics or the consuming world remains authoritative for forces, collisions, and outcomes. Physics' raw `Physics.Collision.ContactObservation` and Gestures' assessed `ContactObservation` are different contract levels; a selected adapter/assessment MicroBundle must map them explicitly. See [Physics↔Gestures MicroBundle arbitration](PHYSICS_MICROBUNDLE_ARBITRATION.md). |
| Gesture semantic ontology mapping | Address gesture concepts without confusing semantic coordinates with providers, activity definitions, sessions, or runtime composition | **Design mapping.** [Gesture ontology mapping](GESTURE_ONTOLOGY_MAPPING.md) now uses the canonical nine layer names confirmed by Workshop Experience Theory and the runtime `OntologySignature`: Paradigm, Domain, Kingdom, Phylum, Class, Order, Family, Genus, Species. The approved Gesture-specific integer vocabulary and coordinates remain unresolved; Moniker and TopicToken are concepts, not layer names. See the [ontology coordination fixtures](GESTURE_ONTOLOGY_FIXTURES.md) for vocabulary-pending examples. |
| Activity model and fluent authoring | Classify reusable activities, define phases and roles, and propose validated runtime patches against versioned sessions | **Initial builder implemented and test-backed; runtime coordination planned.** `ActivityDefinitionBuilder` creates immutable versioned definitions with classifications, phases, role bounds, and Gesture references. An optimistic `ActivityDefinitionPatch` proposal now checks expected-version compatibility, but a general session coordinator and atomic patch engine are not implemented. See [activity model and fluent authoring](ACTIVITY_ONTOLOGY_AND_FLUENT_AUTHORING.md) and [Gesture ontology mapping](GESTURE_ONTOLOGY_MAPPING.md). |
| Multi-participant coordination | Assign participants to roles, coordinate shared events/clocks, sequence prerequisites, and represent waiting or blocked work | **Partial executable references.** `CrowdTraversalStepper` now advances per-agent route intent over host-authored waypoints and a host-supplied segment-clear query, with joining, yielding/rejoining, bounded group-centering, and exit completion. `CrowdResponseScheduler` remains intent scheduling only. This is not pathfinding, geometric avoidance, queue/deadlock resolution, or achieved physical movement. See [Crowd Flow Reference](CROWD_FLOW_REFERENCE.md) and [multi-participant choreography](MULTI_PARTICIPANT_CHOREOGRAPHY.md). |
| Population execution and baking | Reuse compatible inputs, schedule update cadence, preserve stable identities, and produce compact representation-neutral data | **Partial executable foundation plus planned work.** Extremus has a CPU reference baker for deterministic placement/assignment records; it does not bake poses or solve navigation, collisions, or LOD. |
| Observed Gestures and audience response | Represent an individual or group procedure as an observable event; let each observer interpret it and independently choose a reaction | **`GestureObservationEvent` implemented and tested; no event bus, perception engine, or universal social/emotion engine claimed.** The scene/agent host owns perception and social policy, Gesture procedures can supply a chosen response, and physical outcomes remain host/Physics-owned. See [multi-participant choreography](MULTI_PARTICIPANT_CHOREOGRAPHY.md#a-gesture-can-become-a-spectacle). |
| Domain procedures | Compose reusable motion into soldier, vehicle, starport crew, tool, film-set, crowd, dance, and other procedures | **Consumer/provider territory.** These are examples of the breadth the abstractions should support, not a claim that every provider or scene exists today. |
| Realization and physical truth | Resolve world anchors, physical outcomes, observer-relative fidelity, and GPU presentation | **Explicit ownership boundary.** Physics owns authoritative physical outcomes; Renderer chooses observer-relative representation/fidelity; Visualize presents it. Gestures must not claim those responsibilities. |

## A procedure from intent to evidence

1. **Acquire capability.** A consumer discovers which procedures a provider offers. A provider can describe actions without embedding the actor, vehicle, or game engine into the core package.
2. **Filter for the actor and situation.** The consumer uses role, identity, available anchors, capability, and current state to narrow the available procedures. Selection policy belongs to the consumer/domain; a demo fixture must not be mistaken for the runtime.
3. **Bind the environment.** The consumer supplies valid anchors, constraints, timing, and context. Gestures should not invent world geometry or authoritative contact.
4. **Evaluate deterministically.** A declared time and stable identity produce inspectable output. Variation remains bounded and reproducible.
5. **Coordinate when needed.** A multi-participant activity adds roles, dependencies, shared timing, and interruption/re-entry rules; simple gestures need not pay for a coordinator.
6. **Realize through the correct owner.** The consumer may pass evaluated data to a presentation system. Physics decides physical outcomes; Renderer selects fidelity; Visualize draws.
7. **Observe and verify.** Record whether the requested procedure was merely scheduled, evaluated, presented, or physically achieved. These are different claims.

## The contract that keeps the domain reusable

- **Engine-neutral core:** no Unity, WPF, Renderer, GPU API, or game-specific types in the core contract.
- **Data before presentation:** a procedure and its evaluated result are inspectable without requiring a particular renderer.
- **Determinism before optimization:** batching or GPU evaluation must preserve stable identity and output semantics; it is not a license to change behavior.
- **Intent is not outcome:** a scheduled response is not completed movement; a pose is not contact; a path is not collision resolution.
- **No universal coordinator by default:** individual procedures, multi-person choreography, and population workloads are related but distinct capabilities.
- **Evidence follows the artifact:** generated SVGs must be traceable to the real implementation and fixture inputs. Conceptual images must say they are conceptual. Native SVG is not GUI.SVG usage.

## Living-documentation rule

Each important concept should have the most truthful visual proof available:

1. **Executable evidence first:** generate the image from real implementation output where that output exists, and make CI regenerate/validate it.
2. **Conceptual map when implementation is absent:** illustrate the relationship and label it as a proposal or research model.
3. **Expose the inputs and boundaries:** stable IDs, units, timebase, sample count, algorithm version, and excluded claims should be discoverable near the image.
4. **Prove only what the artifact can prove:** XML validation proves well-formedness; snapshot parity proves agreement with the generator; neither alone proves visual clarity or physical correctness.
5. **Name GUI.SVG honestly:** mark it `USED` only after the generator actually calls `TheSingularityWorkshop.GUI.SVG`. This map is currently native SVG and says `NOT USED`.

## Recommended next proof surfaces

- A provider → actor filtering → selected procedure example generated from real provider contracts, clearly distinguishing any standalone fixture from runtime evidence.
- A kinematics/joint-limit comparison driven by the existing research-prototype output, with unreachable targets and failure states visible.
- A contact/recovery timeline that separates requested motion, observed contact, policy decision, and authoritative physical outcome.
- A multi-participant choreography view showing roles, dependencies, shared clock, waiting/blocked states, and observed completion—not just figures arranged in a scene.
- A population work/cadence view backed by actual scheduler/baker outputs, explicitly separating intent schedules, deterministic placement, pose evaluation, and renderer LOD.

These are a proof backlog, not claims that all five surfaces already exist. Prefer extending a real generator and testing its output over hand-drawing a picture that looks more complete than the implementation.


## Capabilities are not compatibility, and representation is not authority

Gestures' scope includes more than an actor moving from one pose to another. A provider may describe reusable procedures and the intended behavior of a component inside a larger system: a vehicle subsystem, a toy mechanism, a crew operation, or an articulated object. A flight simulator may need to represent a vehicle's intended/nominal behavior alongside its current player-driven state, so the experience can explain the difference between what the vehicle should be doing and what the player is currently making it do. That representation is a consumer-facing use of capability and procedure data; it does not make Gestures the flight model or the authority over the vehicle's state.

Likewise, two providers advertising the same operation name does not make them compatible. A tanker and a station may both advertise docking, while their interfaces, geometry, scale, constraints, and supported procedure versions make a particular pairing invalid. The higher-level experience declares the desired composition, and MicroBundle arbitration evaluates which declared bundles, versions, configurations, and capabilities can be composed. Gestures may describe and evaluate the selected procedure; it must not silently authorize an incompatible operation or claim the physical result succeeded.

The manifest/configuration/arbitration boundary and a worked docking example are documented in [Physics and Gestures: MicroBundle Arbitration Without Package Coupling](PHYSICS_MICROBUNDLE_ARBITRATION.md). The current descriptor model's limits remain explicit there; this conceptual scope statement does not imply that a full semantic compatibility checker or flight-dynamics model exists in Gestures.

---

**Domain summary:** Gestures owns reusable physical procedures and deterministic motion evaluation. It can grow coordination and population-execution capabilities where reusable primitives are justified. It does not own the world, physical truth, actor/game state, observer-relative rendering, or GPU presentation.
