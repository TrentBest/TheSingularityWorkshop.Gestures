# Provider-driven capability acquisition and crewing

## Why this slice exists

Gestures was conceived for raWWar because a soldier should not need built-in knowledge of every building, vehicle, aircraft, or piece of equipment. A soldier learns reusable physical capabilities (for example, squad marching, climbing, lifting, handling, operating, and taking a station). An environment or asset exposes the procedures appropriate to itself. Actors discover and request those procedures, then register against the provider's target/anchor contract.

The environment supplies the procedure; the actor supplies learned capability and qualification; the consumer/host validates compatibility and orchestrates the work. Gestures evaluates motion. It does not own tactical intent, task authorization, world navigation, or authoritative physical outcomes.

## Canonical scenario

1. A squad receives an assignment to report to a barracks under construction. The squad already knows how to march as a squad; its members do not need to know the barracks' construction choreography.
2. At the barracks' staging area, the host confirms arrival and queries the building's Gesture provider for available procedures and a registration profile.
3. The provider returns stable, versioned offers, target kind/topology requirements, registration-pose data, anchors, and task/procedure references. Registration pose is requested separately from an action Gesture.
4. The consumer validates each actor/rig against the profile and registers the compatible squad or sub-cohort. The building's procedures can now coordinate the registered actors through construction-specific work: approach, stage, carry, lift, secure, inspect, or other authored tasks.
5. During training, each soldier acquires explicit role qualifications (for example, driver, gunner, commander, loader, or maintenance crew). Qualification is actor-owned evidence, not a hidden assumption in the tank provider.
6. When the tank is complete, the squad marches to the vehicle. The tank's provider exposes crew-station offers and the required actor capabilities, anchors, station registration poses, and procedures.
7. Each soldier requests a station for which their qualifications satisfy the offer. The consumer resolves conflicts and capacity (one driver station cannot be assigned to two soldiers), registers each soldier to the corresponding role-specific mapping, and composes the crew procedure.
8. The tank's provider supplies the physical procedures for entering, moving through, occupying, securing, and operating its stations. The soldiers do not need to know tank-specific choreography in advance; they need the qualified capabilities required by the provider.
9. The host/Physics simulation confirms contact, occupancy, restraints, equipment state, and operational outcomes. Reaching the final pose does not prove successful boarding or a functioning crew.

This is the core abstraction: **actors bring capabilities; environments expose procedures; registration binds compatible actors to provider-defined work.**

## Responsibility split

| Concern | Owner |
| --- | --- |
| Squad intent, orders, training progression, qualification evidence, role choice, tactical policy | Consumer (for example raWWar / FSM_API experience) |
| Available environment procedures, offer identity/version, target requirements, anchors, registration profile, station/task vocabulary | Environment or asset Gesture provider |
| Actor-perspective eligibility and explainable rejection reasons | Gestures selection primitives plus consumer policy |
| Concrete rig topology, mapping, registration validation, instance identity | Consumer/host-owned rig adapter |
| Task dependencies, capacity, reservations, routing, interruption and re-entry | Consumer/host coordinator |
| Deterministic procedure/pose evaluation, phase/variation, reusable motion response primitives | Gestures |
| Collision, contact, support, balance, achieved occupancy, equipment state and physical consequences | Host / Physics |
| Observer-relative representation and GPU manifestation | Renderer / Visualize |
| Destination canon, scene/beat identities and visitor route | StoryBuilder |

A provider may offer work to an actor, but it does not assign itself authority over the actor's intent or training record. An actor may be qualified for several roles; the host resolves current station availability and task assignment. A station offer is not a guarantee that a particular actor can physically reach or occupy it.

## Model the concepts separately

- **Capability:** a reusable actor ability or qualification such as squad-march, climb, lift-team, vehicle-entry, drive, load-main-weapon, or maintain-engine. Capabilities are semantic identifiers, not canned animations.
- **Offer:** a provider's versioned declaration that a procedure is available under stated requirements.
- **Registration profile:** target kind, expected transform/effector vocabulary, registration pose, coordinate/unit conventions when required, semantic anchors, and compatibility version.
- **Registration instance:** one concrete actor/rig bound to a validated profile and mapping. Never confuse provider offer identity with actor instance identity.
- **Role/station:** a provider-defined position in a shared procedure (e.g. tank driver station) with capacity, required qualifications, anchors, and station-specific procedures.
- **Task/procedure:** ordered or branched work that can be composed from reusable Gestures and host-owned task gates.
- **Evidence:** explicit host observations proving staging, contact, occupancy, equipment state, or task outcome. Gesture progression is not evidence of these outcomes.
- **Cohort:** temporary grouping of compatible registered instances for shared scheduling/batched evaluation. A squad is a social/command formation; an execution cohort is not necessarily the same thing.

Do not collapse these into one Gesture object or one universal actor/skeleton type.

## The environment can operate upon the squad

The provider's procedure can describe a multi-participant operation in which the environment coordinates the registered actors. It is not necessarily “each soldier independently plays an animation.” A construction procedure may require synchronized lifting, ordered handoffs, shared load positioning, or one actor holding while another secures. A vehicle crew procedure may require several stations to be occupied and coordinated phases to occur in a prescribed order.

The provider describes the procedure and required participant roles. The coordinator assigns participants, schedules phases, handles blocked/late/unavailable participants, and gathers evidence. Gestures evaluates each participant's requested motion and any shared timing/phase data. Physics/host determines whether the load moved, a grip held, a hatch closed, a station was occupied, or the vehicle actually became operational.

## API and implementation boundaries

Existing implementation already contains deterministic target-profile discovery (GestureTargetDiscovery), actor-capability/anchor offer filtering (GestureOfferSelector), ordered multi-effector procedure definitions (GestureActionProcedure), synchronization-group definitions, activity definitions, and starport role/task graph examples. Existing tests cover these pieces separately.

The following are **implemented and test-backed**: deterministic provider target-profile discovery; actor-capability/anchor offer filtering; a provider-owned, versioned `GestureRegistrationProfile`; deterministic semantic anchor/effector compatibility evaluation for a named actor instance and concrete target instance; a distinct registration-pose Gesture reference; version-aware binding of registration requirements to discovered provider/offer metadata; explicit rejection of provider, offer, version, target-kind, and unadvertised registration-Gesture mismatches; ordered multi-effector procedure definitions; synchronization-group definitions; and activity definitions. `GestureRegistrationEvaluator` reports missing anchors and effectors independently. `GestureRegistrationBinding` reports stale versions distinctly and binds only when provider metadata and the advertised registration Gesture agree. Neither type mutates registration state or claims that the registration pose was physically achieved.\n\nThe following are **not yet claimed as implemented**: a public provider runtime interface, concrete rig topology/mapping adapter, registration lifecycle/state store, role qualification ledger, station-capacity allocator, provider-driven multi-actor execution coordinator, or an end-to-end tank crew consumer.

The first implementation must compose the existing primitives before inventing new parallel abstractions. It should prove one provider → multiple qualified actors → role-specific registration → coordinated procedure → explicit host evidence path. It must preserve the existing simple snake proof as a divergent-topology regression target; snake articulation is a different topology, not a special case of humanoid/squad behavior.

## First implementation vertical slice

Use a small synthetic environment provider and a small crew/actor fixture; do not hard-code raWWar types into the Gestures package.

1. Define the minimum provider offer and registration-profile contract needed to bind a target instance. Include stable provider/offer/version identity, query-local result handles only as ephemeral lookup, target kind, capability requirements, registration pose reference, and required semantic anchors.
2. Define explicit registration outcomes: compatible, compatible-with-mapping, missing transform, ambiguous mapping, unsupported profile version, registration pose not achieved, and provider/offer unavailable. Exact public enum names should follow repository naming conventions.
3. Keep role qualification evidence separate from a provider's station definition. Test eligible, ineligible, and multiply qualified actors.
4. Define station capacity and reservation/assignment separately from gesture evaluation. Test contention and deterministic assignment independent of input enumeration order.
5. Compose a multi-actor procedure with at least two roles and a synchronization/dependency boundary. Keep per-actor progress and identity independent.
6. Feed host-supplied staging, contact, occupancy, and task outcome observations into the coordinator. A completed pose alone must never advance a physical task gate.
7. Add deterministic replay and negative tests for unavailable provider, stale offer version, incompatible mapping, missing evidence, interruption, and a participant becoming unavailable.
8. Demonstrate scalar reference output parity and document exactly which work is shared and which state remains per participant.

## Acceptance

- A soldier/actor does not need to contain building- or vehicle-specific movement knowledge.
- A provider can offer different procedures and roles for different target kinds without a universal skeleton.
- Registration pose is distinct from action procedures.
- Actor qualification and provider role requirements are independently represented and checked.
- A provider-defined multi-participant procedure can be coordinated without making Gestures the FSM, navigation system, or Physics solver.
- Every physical success gate consumes explicit host evidence.
- The simple snake topology remains a first-class regression proof.
- Documentation and generated exhibits distinguish implemented evidence from conceptual scenario content.

## StoryBuilder exhibit direction

The Motion Observatory/Foundry can show the same principle at increasing scale: a segmented snake discovers a compatible motion profile; a squad approaches a building and registers with its provider; a trained crew discovers and fills a tank's role stations; a multi-participant procedure coordinates the crew; the world confirms the outcome. The visitor should see the provider/actor handshake and role assignment as diegetic systems, not as a conventional API diagram. StoryBuilder owns destination canon, route and scene/beat identities; Gestures supplies verified motion and provider-contract evidence.