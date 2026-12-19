# Gestures: the domain of motion

> **Architecture statement.** Gestures is the reusable domain of motion: how things move, articulate, respond, coordinate, and express a procedure over time. It is not limited to biological animation, humanoid skeletons, canned poses, or a single rig topology.

## The abstraction

Anything that moves is a potential Gestures target.

Examples include:
- **Continuous articulated bodies:** snakes and other segmented creatures, tentacles, tails, worms, multi-link appendages.
- **Quadrupeds and other animals:** rabbits, dogs, cats, birds, insects and creatures with wings, antennae or multiple limb pairs.
- **Humanoids and populations:** soldiers, workers, performers, crowds and coordinated groups.
- **Mechanisms:** hinges, linkages, robotic arms, turrets, tools, doors, actuators and industrial equipment.
- **Vehicles and larger systems:** steering, suspension, deployable structures, moving assemblies and mechanisms with multiple articulated subsystems.
- **Abstract motion:** trajectories, oscillation, response curves, synchronization, phase relationships, coordinated movement and constrained transitions.

The snake rig is an important earlier divergent-topology proof: motion cannot assume a torso with four limbs, or even a finite set of conventional limbs. The rabbit and soldier work extends that principle with different biological and operational requirements. Existing cat/quadruped and mechanism examples are further evidence that target topology is a consumer-specific fact, not a universal Gestures schema.

## What "physics of motion" means here

Gestures owns the reusable motion description and evaluation domain: reference procedures, local transform trajectories, articulation, motion-response models, bounded capability/identity variation, temporal phase, and coordination between moving parts or participants.

That does **not** make Gestures a replacement for the Physics/world simulation:
- Gestures may describe a requested trajectory, articulated pose, response model, contact intent, or coordination phase.
- A consumer/adapter maps those requests to a concrete target and its actual topology.
- Physics/world simulation determines authoritative forces, collision, contact, balance, constraints, impulses, and achieved physical state.
- Gestures may consume explicit observations from that owner to choose or evaluate subsequent motion, but must not infer a successful physical outcome from a requested pose.
- Renderer/Visualize manifest the evaluated/achieved state at observer-appropriate fidelity; presentation does not become simulation authority.

In short: **Gestures describes and evaluates motion; Physics establishes physical consequence.** The two domains collaborate without collapsing into each other.

## The architecture must accommodate divergent motion models

A single abstract motion pipeline must not imply a single body model.

| Motion family | Example | Important structure |
|---|---|---|
| Segmented / continuous articulation | Snake | Ordered links, distributed curvature, propagated phase, travelling waves |
| Quadruped | Rabbit, dog, cat | Axial chain plus domain-specific limb pairs and gait phases |
| Winged / multi-appendage | Bird, butterfly | Wing articulation, asymmetric control surfaces, takeoff/landing phases |
| Humanoid | Soldier | Bipedal stance, hand/foot procedures, equipment and interaction anchors |
| Mechanism | Robotic arm, turret, door | Joints, axes, limits, link geometry, actuator response |
| Vehicle / assembly | Suspension, deployable structure | Coupled subsystems, steering/actuation and relative motion |
| Multi-agent / choreography | Marching unit, crowd, dance | Participant roles, phase/cadence, event coordination, individual variation |

These are different kinematic and procedural structures. Shared infrastructure should emerge from proven common needs such as stable identity, time/phase sampling, deterministic reference evaluation, named target channels, bounded response, diagnostics, and inspectable traces—not from forcing every target into a skeleton.

## Layers of motion

The domain should be developed as interoperable layers, with explicit capability declarations and no hidden requirement that every target implement every layer.

1. **Motion description** — identity/version, procedure, phases, target channels, keyframes or other reference functions, optional anchors and constraints.
2. **Target structure** — topology, coordinate conventions, rest/registration pose, channel mapping, capabilities and validation. This belongs to a target/profile/adapter contract, not a universal humanoid rig.
3. **Reference evaluation** — deterministic sampling at a supplied time/phase, producing requested local motion values. Each named point is an independently addressable trajectory; its own bounded phase, tempo, and amplitude ranges may keep it tightly aligned with or deliberately loosen it from the ideal procedure. `GestureMotionTraceSampler` exposes synchronized pose snapshots and per-point traces for inspection.
4. **Motion response** — velocity/acceleration-aware tracking, damping, limits, adaptation and stable individual variation. Keep reference models distinct from contracts until validated.
5. **Articulation / constraint solving** — hierarchy composition, joint limits, IK, coupled links and solver diagnostics, introduced as optional capabilities with explicit inputs/outputs.
6. **Physical interaction** — contact intent and observations cross the Physics/host boundary; authoritative world response stays there.
7. **Coordination** — sequencing and synchronization among parts, procedures, agents or mechanisms, without taking over a consumer's behavior state machine.
8. **Execution and presentation** — compatible batching, scalar parity, Renderer/Visualize handoff and observer-relative fidelity.

A simple target may use only trajectory evaluation. A snake may need distributed articulation and travelling curvature. A rabbit may need a species-specific bound. A soldier may use bipedal procedures and anchors. A mechanism may need bounded hinge response. A crowd may use phase coordination. All remain part of one motion domain without requiring one solver or one skeleton.

## Current implementation truth

The current repository has a deterministic CPU named-transform evaluator, normalized keyframes, semantic anchors, stable seeded speed/lateral variation, deterministic target-profile discovery, scalar spring-damper response, planar articulated-link research, marching-cohesion progression, crowd-response scheduling, and broader procedure/choreography fixtures.

Those capabilities are not interchangeable and do not imply a complete universal motion engine:
- The base evaluator interpolates named local transforms; it does not automatically resolve arbitrary rig hierarchies.
- Discovery profiles are not concrete rig registration.
- The planar articulated prototypes are not a general 3D articulated-body solver.
- The scalar spring-damper is not rigid-body physics or coupled articulated dynamics.
- The current motion/response contracts do not yet establish universal IK, collision, contact, balance, or GPU execution.
- A sample fixture proves only the behaviors its tests actually assert.

Keep the implementation status and evidence level explicit: **specified**, **implemented**, **verified**, **demonstrated**, and **measured** are distinct.

## How to prove the abstraction

Use divergent consumers as architectural tests, not as the definition of the domain:

1. **Snake:** validate a segmented body with distributed articulation and travelling motion; preserve the simple snake rig as a first-class non-limb topology proof.
2. **Quadruped / rabbit:** validate axial articulation, independent appendages, species-correct locomotion and a hindlimb-driven bound.
3. **Humanoid / soldier:** validate bipedal procedures, anchors, cadence and multi-person coordination.
4. **Mechanism:** validate a non-biological articulated target with bounded joint response and explicit target mapping.
5. **Multi-agent motion:** validate phase, role and synchronization contracts while preserving per-identity variation.

For each, document the target topology and mapping assumptions, reference procedure, supported motion capabilities, failure diagnostics, deterministic tests, and what remains owned by the consumer or Physics. Do not use one successful fixture as evidence for every topology.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Reusable motion definitions, reference procedures, deterministic motion evaluation and motion-domain contracts | Gestures |
| Behavioral intent, decision-making, lifecycle and domain-specific state | Consuming Experience / FSM_API |
| Concrete target topology, registration pose, asset-specific mapping and compatibility | Target provider / consumer adapter |
| Authoritative forces, collisions, contact, balance, constraints and achieved physical outcomes | Physics / world simulation |
| Rendering, GPU manifestation, observer-relative detail and presentation | Renderer / Visualize |
| Narrative canon, authored scenes, visitor route and beats | StoryBuilder |
| Device/session timing and input capture | Host / MyVR |

## StoryBuilder / Motion Studio presentation

Present Gestures as a **Motion Observatory** or **Motion Foundry**: a first-person 3D laboratory where visitors can inspect how radically different things move while sharing reusable motion-domain infrastructure.

The hero exhibit should juxtapose:
- a snake's travelling wave moving down its segmented body;
- a rabbit gathering and launching into a bound;
- a soldier performing a coordinated procedure;
- a mechanism articulating around a constrained axis;
- a population whose phase and individual expression can be inspected.

Let the visitor inspect target topology, motion phases, sampled channels, response traces, capability declarations, and the boundary between requested motion and Physics-observed outcome. Build each display from actual evaluator output wherever possible. Clearly label synthetic, conceptual, planned, and hardware-verified content.

StoryBuilder owns the canonical destination, scene/beat identities, characters, dialogue and visitor route. Gestures supplies motion exhibits, technical evidence and required interactions. Renderer/Visualize own the manifestation. The Pages experience must not be mistaken for a README or claim native runtime integration when it is only a browser-side illustration.

## Acceptance order

1. Reconcile the existing snake, quadruped, humanoid, mechanism and population fixtures into a truthful capability/evidence matrix.
2. Preserve the simple snake rig as a segmented-articulation reference; document its exact implemented behavior and tests before extending it.
3. Establish the narrowest reusable target/topology mapping contract justified by those fixtures; do not impose a universal skeleton.
4. Validate motion-response models and optional articulation/constraint layers independently of authoritative Physics.
5. Complete rabbit and soldier vertical slices as distinct consumers of the general motion domain.
6. Establish a Renderer/Visualize pose/evidence handoff that preserves identity, phase and authority.
7. Coordinate the Motion Observatory/Foundry visitor route with StoryBuilder and build the immersive Pages experience from verified evidence.

No package publication, merge to `master`, branch deletion, or Pages deployment is authorized by this architecture document.
