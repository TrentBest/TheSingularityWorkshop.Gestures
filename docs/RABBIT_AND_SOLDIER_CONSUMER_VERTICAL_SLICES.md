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

### Required procedures

1. **Rest / crouch:** compact body profile with gathered hindquarters and a stable low centre.
2. **Listen / alert:** head response plus independently evaluated left/right ear aim; ear motion may lead or lag head motion.
3. **Hop:** gathered crouch → hindlimb compression → hindlimb-driven launch and forequarter fold → airborne tuck with hind feet trailing/folding under → forepaw-first contact request → hindquarters follow-through and absorption request → low crouch settle.
4. **Sniff / graze / chew:** distinct head, neck and jaw rhythms rather than a generic bob.
5. **Groom:** localized paw/head/body sequence.
6. **Foot-thump / alarm:** a distinct alarm procedure; physical ground impulse remains Physics-owned.
7. **Evasive bound:** faster, stronger variant of the rabbit-specific bound, not a four-beat dog run.

The first implementation slice is rest, listening and one complete hop cycle. Add the remaining repertoire after the first slice is validated against the actual model.

### Rabbit tests and evidence

- Stable, consumer-local transform identifiers and explicit adapter mapping diagnostics.
- Keyframe ordering and complete-cycle coverage.
- Continuity checks at phase boundaries; bounded local translation/rotation excursions.
- Hindlimb launch and forepaw-first contact are explicit authored phases, not inferred from a generic leg cycle.
- Independent ear response is observable in the listening procedure.
- Stable identity-derived variation; same identity/seed/procedure reproduces the same samples.
- Reordered population evaluation preserves per-identity output.
- Compact observer-tier projection preserves identity and phase; it is a presentation projection, not a different behavioral state.
- Record scalar reference output, allocations, latency and fidelity before proposing batching or GPU work.
- Keep contact, balance, impulse and achieved root movement explicitly outside evaluator assertions.

FSM_API remains the authority for rabbit and per-part behavioral state. Gestures evaluates the procedure selected from those states. The Bunnies consumer supplies the mapping and drives progression.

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
