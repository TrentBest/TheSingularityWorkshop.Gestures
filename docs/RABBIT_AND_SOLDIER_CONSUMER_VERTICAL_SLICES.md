# Rabbit and Soldier Consumer Vertical Slices

> **Status: implementation plan and consumer contract.** This document records two important consumer proofs of the broader Gestures motion domain. It does not define the domain's boundary, claim a production 3D rig runtime, a completed rabbit gait, live actor integration, or a deployed Motion Studio.

## Purpose

Gestures is the reusable domain of motion — anything that moves. The earlier segmented snake rig, existing quadruped/mechanism fixtures, and broader motion-response/choreography work establish that the abstraction is not limited to humanoids or limb-based animals. This document focuses only on two next consumer proofs: rabbit and soldier. See [Motion Domain and Divergent Rigs](MOTION_DOMAIN_AND_DIVERGENT_RIGS.md) for the full architecture.


- **Rabbit (non-humanoid quadruped):** species-specific locomotion and expressive behavior, with a hindlimb-driven bound rather than a canine trot.
- **Soldier (humanoid):** reusable movement and coordinated-action procedures without making Gestures the owner of tactical intent, qualification, weapon outcomes, or soldier state.

The examples are consumers of the existing engine-neutral procedure/evaluation model. They must not create a second skeleton runtime or force either domain's vocabulary into a universal bone schema.

## Authority and data flow

| Concern | Authority |
|---|---|
| Behavioral state, intent selection, transitions and interruption policy in the Bunnies consumer | FSM_API / consumer |
| Soldier intent, formation state, tactical rules and consequences | raWWar / consuming Experience |
| Procedure definitions, normalized keyframes, named local transforms, deterministic reference evaluation | Gestures |
| Concrete rig topology, rest pose, asset-specific transform mapping and compatibility diagnostics | Consumer/armature adapter |
| Contact, impulses, balance, collision, achieved locomotion and weapon/projectile outcomes | Physics / owning simulation |
| Observer-relative detail and visual manifestation | Renderer / Visualize |
| Destination identity, scene/beat sequence, characters, dialogue and narrative canon | StoryBuilder |
| Device/session capture and coordinate/time conversion | MyVR / host |

A requested transform is not proof of achieved motion. Gesture progress is not behavioral authority. A rendered pose is not a physical outcome.

## Rabbit vertical slice

### Consumer-owned provisional transform vocabulary

Use the actual rabbit asset and adapter to validate the mapping. The following names are design vocabulary, not public Gestures API or canonical ontology tokens.

- Axial chain: `root`, `pelvis`, lumbar/spine segments, `shoulder_chest`, `neck`, `head`.
- Ears: independent left/right ear bases and flexible pinna/tip transforms.
- Forelimbs: shoulder, upper segment, forearm, wrist, forepaw and toe transforms on each side.
- Hindlimbs: hip, powerful thigh, hock, metatarsal, hindpaw and toe transforms on each side.
- Tail; jaw/whiskers only when the selected asset supports them.

The adapter must report missing, duplicate, ambiguous or unsupported mappings. Do not silently drop required transforms or infer a universal parent hierarchy from names.

### Implemented procedure repertoire

The public `RabbitGestureCatalog` now exposes nine executable, engine-neutral procedures:

1. **Rest / crouch** — settled body with subtle chest/spine breathing and independent ear adjustments.
2. **Listen** — stable posture with separately expressive left/right ears.
3. **Sniff** — cautious head/nose extension and recovery.
4. **Graze** — head-down feeding posture with jaw/chew motion and scanning ears.
5. **Groom** — seated self-care with alternating forepaw-to-muzzle strokes.
6. **Startle** — brief freeze/raise response with independent ear elevation.
7. **Hop** — gather, hindlimb launch, airborne tuck, forepaw-first contact request, and settle.
8. **Flee** — stronger hindquarter gather and evasive bound with a compact airborne phase.
9. **Dig** — one alternating forepaw stroke: brace, reach, rake, release, and reset.

These are procedure definitions and evaluated named local transforms, not a behavioural decision engine. The Bunnies/FSM_API consumer decides which procedure is active and when it starts, repeats, pauses, resumes, or is interrupted. Foot-thump remains a proposed additional procedure; any actual ground impulse is Physics-owned.

### Rabbit tests and evidence

- Catalog identity tests cover all nine public procedure IDs.
- Rest/graze tests distinguish settled-root breathing from jaw/chew motion and preserve independent ear output.
- Sniff/groom tests distinguish nose investigation and alternating forepaw self-care.
- Startle/flee tests check alert ear elevation, hindlimb gather, and airborne root/forepaw relationships.
- Continuity tests sample immediately before and after every internal authored boundary for the six newly added micro-behaviours.
- Existing hop/dig tests retain hindlimb launch, forepaw-first contact request, alternating dig stroke, and phase continuity coverage.
- Stable identity-derived variation remains deterministic and bounded; population-order independence is separately tested in the Bunnies consumer adapter.
- Keep contact, balance, impulse, excavation, and achieved root movement explicitly outside evaluator assertions.

Remaining validation is consumer-side: map the named channels to the actual Bunnies asset, report unsupported/ambiguous channels, and verify the shared pose path against the consumer's FSM_API-owned behaviour state.

FSM_API remains the authority for rabbit and per-part behavioural state. Gestures evaluates the procedure selected from those states. The Bunnies consumer supplies the mapping and drives progression.

## Soldier vertical slice

The public `SoldierGestureCatalog` now exposes `soldier.tactical-advance`, `soldier.march`, `soldier.controlled-halt`, and `soldier.salute`. The tactical-advance procedure includes provider-defined weapon-support/control anchors. The catalog and tests prove reusable named-transform procedures and deterministic seeded variation; they are not a complete soldier controller, tactical movement model, or formation solver.

Extend the catalog incrementally into reusable procedure examples:

- fall-in, formation entry/exit, and halt cues as motion procedures only;
- paired hand placement and synchronized interaction;
- equipment handling with provider-owned anchors;
- kneel, take cover, recover to standing, and other non-locomotion procedures;
- explicit pause, cancel and interruption boundaries.

Keep formation membership, orders, tactical choice, soldier qualification, weapon state, hit resolution and mission consequences in raWWar / the consuming Experience. Gestures supplies reusable procedure data and evaluation only. A procedure may expose expected phases and evidence keys, but the host decides whether required evidence exists and whether the action is authorized or successful.

### Soldier tests and evidence

- Preserve the existing fixture's deterministic local-transform and anchor tests.
- Add phase identity/order and lifecycle-boundary tests before introducing a coordinator.
- Test interrupted and resumed evaluation only where an explicit existing contract supports it; do not invent lifecycle semantics by implication.
- Validate consumer mapping failures and unsupported rig roles.
- Ensure no test interprets a desired hand/foot pose as contact, locomotion, weapon readiness or tactical success.

## Shared capabilities to extract only after both examples prove them

Potential shared concepts include stable procedure identity/version, normalized phase timing, named local transform samples, semantic anchor references, deterministic identity-derived bounded variation, and inspectable evaluation traces.

Do not prematurely standardize:
- a universal humanoid/quadruped bone list;
- a single hierarchy or rest-pose schema;
- animal and soldier behavioral state machines;
- a general 3D IK/dynamics solver;
- live input recognition or device tracking;
- renderer-specific rig formats.

Optional hierarchy/armature metadata remains a separate design decision informed by concrete consumer adapters and the existing articulated-motion proposal.

## Motion Studio / StoryBuilder presentation handoff

The Motion Studio is a full-screen, first-person 3D laboratory—not a conventional documentation page. Its central exhibit should let visitors compare:

1. a rabbit's gather/launch/flight/landing procedure;
2. a soldier's coordinated movement procedure;
3. the named local transforms and semantic anchors being evaluated;
4. the distinction between requested pose, consumer state, and Physics-reported achieved outcome;
5. near/ambient/distant representation tiers without changing entity identity or behavioral state.

Use the shared Workshop scene grammar and authored destination/scene/beat identities from StoryBuilder. StoryBuilder owns canon and visitor route; Gestures owns the technical station requirements and evidence. Renderer/Visualize own manifestation. Do not invent scene IDs, dialogue, characters, or route chronology here.

Every exhibit must label its evidence level: **implemented**, **evaluator-backed**, **synthetic input**, **conceptual**, **planned**, or **hardware-verified**. A static illustration or browser-only animation must never be described as the native runtime executing Gestures.

## Acceptance order

1. Validate the rabbit adapter against the actual Bunnies model and land rest/listen/hop reference fixtures with deterministic tests.
2. Extend the soldier fixture with a small, test-backed procedure/lifecycle example while preserving raWWar ownership.
3. Compare both consumers and promote only genuinely shared concepts into stable contracts.
4. Generate living evidence from real evaluator outputs and tests.
5. Agree the StoryBuilder authored-scene handoff and Renderer/Visualize scene-frame adapter.
6. Build and validate the immersive Pages artifact. Deployment remains separately gated by CiAi and explicit owner authorization.

No package publication, merge to `master`, branch deletion, or Pages deployment is authorized by this plan.
