# Adaptive Gesture Guidance and Learned Action Affordances

> **Status: architecture contract with a first implemented spatial-acceptance slice.** Gestures now has a deterministic, host-neutral spatial affordance evaluator for sphere/box targets, named frame and effector matching, tracking confidence/state, monotonic observation age, availability/expiry, and spatial tolerance. It does not claim live controller recognition, device tracking, coordinate conversion, ghost rendering, multi-effector synchronization, arrow forecasting, spell weaving, or skill-conditioned success. See [Spatial Affordance Evaluation](SPATIAL_AFFORDANCE_EVALUATION.md) for the implemented contract and evidence boundary.

## The idea

A Gesture can be more than a pose sequence: it can be a **learnable action affordance**. The player sees a temporary, spatially registered ghost of a possible action, moves a tracked effector or tool into a viable region, and receives immediate feedback about timing, alignment, difficulty, and progress. Completing the cue asks the host to perform the corresponding authored action with the player's avatar or tool.

The ghost is not the authority. It is a projection of a procedure and its current acceptance envelope. The host owns device input and game rules; Physics owns physical contact and motion; the Experience owns outcomes and fiction; Renderer/Visualize/MyVR own presentation in their respective environments.

The Workshop is composing and optimizing established ideas from motor learning, robotics, interaction design, kinematics, and simulation. It is not claiming to have invented those fields.

## Reusable model

A future engine-neutral contract should distinguish these records:

| Concept | Meaning |
|---|---|
| Action definition | Stable identity, version, semantic action, required capability and owning Experience |
| Procedure | Ordered phases, required effectors/tools, target anchors, transitions, and interruption rules |
| Affordance | A currently available target region or trajectory, expressed in a declared coordinate frame |
| Acceptance envelope | Spatial, angular, temporal, velocity, and coordination tolerances for the current skill/context |
| Guidance state | Not offered, appearing, available, degrading, completed, expired, interrupted, or rejected |
| Input observation | Timestamped host observation with source identity, pose/velocity as available, confidence, and frame |
| Completion evidence | The host's rule evaluation and, where needed, Physics' achieved contact/motion evidence |
| Presentation projection | Ghost geometry, color/opacity, particles, sound, haptics, labels and accessibility alternatives |

The core should not depend on OpenXR, a headset SDK, a game engine, a renderer, or a specific controller. Host adapters map device observations to the declared semantic contract. A controller pose is an observation, not a universal domain event. The current evaluator accepts a host-normalized position sample in a named frame; frame conversion and device acquisition remain host responsibilities.

### Acceptance is a region, not always a point

A target can be a point, a volume, a surface patch, a path, an orientation cone, a timing interval, or a combination. A simple spatial target may be represented as a bounded region in a named frame; a richer target can include orientation and velocity tolerances. All dimensions and units must be explicit.

For a normalized error measure (e) and context-dependent tolerance (epsilon), an elementary acceptance rule is:

\[
\operatorname{accepted}(e,\epsilon) \iff e \leq \epsilon
\]

Real procedures may combine several channels and phases. The host decides whether a phase is accepted; Gestures supplies the reusable procedure and tolerance semantics.

## Guidance appearance, color, and expiry

A cue may fade into view as a healthy green affordance. While the opportunity remains valid, it can communicate readiness and alignment. As its time or stability window closes, its presentation may transition toward red and fade away. Difficulty can influence the available window, tolerance, or decay curve—but those are separate parameters and should be authored/tested independently.

A possible normalized presentation model is:

\[
u(t)=\operatorname{clamp}\left(\frac{t-t_0}{T(d)},0,1\right)
\]

where (t_0) is the cue's start, (d) is a difficulty/context parameter, and (T(d)) is a configured opportunity duration. A presentation policy can map (u) to hue/opacity. This is an illustrative policy, not a current implementation formula. Color must never be the only channel: shape, motion, text/audio, contrast, and accessibility settings should convey readiness and expiry too.

Keep three concepts separate:
- **Difficulty:** how demanding the authored action is.
- **Skill envelope:** the player's current acceptable spatial/temporal range.
- **Opportunity lifetime:** how long this particular affordance remains available.

A hard target may be small, short-lived, or both, but the Experience should choose deliberately. A tutorial may deliberately keep a hard target visible longer.

## Learned action families

### Boxing and choreographed combat

A boxing procedure can expose distinct learned actions:
- left/right jab and uppercut;
- left/right block, high/low guard, and paired blocks;
- roundhouse and other defined kicks;
- character-specific specials, such as a Z-shaped tracing gesture that invokes a named signature move.

The player sees the initial action placement in reachable space. For a jab, the cue can begin just in front of the avatar; moving the controller into that target region begins the authored strike. Further target regions can represent permitted strike destinations or combinations. The avatar performs the corresponding authored movement when the host accepts the procedure.

This is **scripted fighting through learned affordances**, not a claim that arbitrary controller flailing becomes valid kung fu. A player first learns a procedure; it then becomes part of their available action repertoire. An opponent or character definition can expose its own vulnerabilities and special-action vocabulary: a neck target may accept a learned kung-fu chop, while other targets expose fists, blocks, or feet.

Gestures owns reusable procedure and target descriptions. The Experience owns combat move lists, unlocks, opponent vulnerabilities, timing rules and stylization. Physics resolves reach, obstruction, collision and actual contact; the combat rules consume that evidence.

### Archery: ghost arrows instead of ghost hands

Archery guidance should be expressed in the language of the action. The player first chooses a shot intent such as snapshot, deliberate long shot, or maximum-range attempt. The procedure then guides loading, nocking, drawing, anchoring and release.

As the bow is drawn, the player sees **ghost arrows and predicted landing regions**, not a fist or foot. The predicted field represents possible outcomes under the current shot state and environment. Weather and wind influence the distribution; the authoritative projectile simulation resolves the actual arrow after release.

Skill can change the shape of the acceptance landscape. A novice may receive many posture/anchor candidates, with overlapping acceptable regions that make a perfect release difficult to discover. As proficiency improves, the Experience can reduce ambiguity and narrow the set toward a clear, repeatable draw/release corridor. This must be a reproducible skill policy, not arbitrary per-frame randomization.

The prediction display must distinguish:
- an illustrative/forecast distribution;
- the player's current draw/aim state;
- the eventual simulated projectile path and impact.

Only the last is an achieved result. A forecast must not be presented as a guaranteed hit.

### Elemental weaving: the flagship Motion Studio / MyVR showcase

The proposed magical school is a strong demonstration of the full loop: a school for children with exceptional magical aptitude, where magic is learned as a precise, embodied craft.

For each casting, the Experience chooses five mutually exclusive active element identities: Air, Earth, Fire, Water, and exactly one of Spirit or Darkness. In other words, Spirit and Darkness are alternatives, not two simultaneously active fifth-and-sixth slots. The five selected identities are assigned to the vertices of an invisible pentagram in a forward casting plane. Their spatial positions and ordering can be re-permuted between casts, while remaining evenly spaced around the circle.

Each vertex presents its rune and a distinct elemental particle language. The player reaches toward two elements at once. When a tracked controller/hand enters a valid affordance, the avatar's corresponding hand follows the player's actual position, while the in-world projection shows elemental energy running up the forearm toward the elbow. Holding a valid connection increases the visible thread thickness. The player switches between elements, weaving the growing strands around a central sphere until the spell's procedure is complete.

The procedure may include:
1. reveal and spatially permute the five runes;
2. select and establish a valid connection to two elements;
3. grow both energy threads while contact is maintained;
4. switch/alternate connections according to the spell's pattern;
5. wrap the strands around the sphere and satisfy the completion rule;
6. release, stabilize, or intentionally abort the weave.

**Burnout is an Experience rule, not a hidden renderer timer.** Prolonged contact can increase a declared strain/overload measure. The Experience decides the safe duration, warnings, recovery, and consequences of burnout. Gestures can describe the hold/transition procedure and expose its timing envelope; Physics may contribute only if the magic system explicitly models physical energy or material interactions. The visual thread thickness is a projection of authoritative weave progress/strain, not the source of truth.

The showcase should make it obvious that the same gesture-guidance machinery supports two simultaneous effectors, moving targets, sustained holds, switching, sequence constraints, skill progression, and an authored failure risk.

## Integration map

| System | Owns |
|---|---|
| Gestures | Action/procedure definitions, phases, semantic anchors, effector roles, acceptance envelopes, timing and deterministic evaluation contracts |
| MyVR | OpenXR/device observations, tracked hand/controller pose, timestamp/frame conversion, spatial input adapter, local ghost presentation and haptic/audio output |
| FSM_UserIO | Platform-neutral semantic input/event values where a real consumer needs them; no raw vendor pose schema by default |
| Experience | Available actions, unlocks, difficulty/skill policy, rules, spell/combat/archery outcomes, burnout and progression |
| Physics | Actual physical body/tool state, constraints, contact, obstruction, projectile motion and achieved outcomes |
| Renderer / Visualize | Observer-relative ghost geometry, avatar projection, rune/particle/thread visuals and fidelity selection |
| StoryBuilder | School, characters, canon, lesson sequence, scenes and narrative continuity |

A cue being visible or accepted is not authorization to execute an arbitrary command. Host policy and Experience rules remain authoritative. MyVR must preserve tracking confidence, timestamps, coordinate frames and loss-of-tracking behavior in its host-owned context; it should not turn a low-confidence pose into a successful action.

## Proposed MyVR vertical slices

MyVR already owns the VR device/session boundary and is the natural host for spatial hand/controller affordances. Its existing work item [MyVR #6](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/6) evaluates semantic VR input through FSM_UserIO without coupling the core to device APIs. This proposal extends that investigation rather than assuming a gesture runtime already exists.

1. **Host-side spatial target proof:** render one neutral ghost target in front of the player; feed a deterministic simulated controller pose through a device-independent adapter; test target entry, exit, tracking loss, timestamp order and frame conversion.
2. **Experience-declared action:** consume one small action definition with a hand effector, target volume, tolerance and expiry; do not invent a second MyVR action schema.
3. **Avatar mapping:** demonstrate requested controller pose versus avatar/rig achieved pose; keep retargeting/IK and physical validity claims explicit.
4. **Two-effector synchronization:** prove a strict two-hand panel interaction and a forgiving lever interaction with deterministic event traces.
5. **Magical weaving prototype:** five rune targets, two active connections, thread accumulation, switching and authored burnout feedback; initially use a portable deterministic simulation, then connect real tracked input.
6. **Physical device validation:** only after software gates pass, verify Quest tracking, comfort, latency, guardian/safety behavior, haptics and rendering on actual hardware.

The MyVR core remains independent of device SDKs. Do not add a Gestures or FSM_UserIO package dependency until the repository's dependency-policy gate and the relevant source/package contracts permit it.

## Acceptance and evidence

- Action definitions serialize deterministically and declare units, coordinate frames, version, effectors, phases and target geometry.
- Acceptance tests cover boundary inclusion, boundary exclusion, overlapping targets, timeout, cancellation, tracking loss, stale timestamps and invalid frames.
- Same definition + observations + seed + policy version produce the same guidance/evaluation trace.
- Difficulty, skill envelope and opportunity lifetime can be varied independently and are observable in test traces.
- A two-effector action proves both strict and forgiving synchronization policies.
- The archery forecast is labelled as forecast; actual projectile outcomes remain simulation-owned.
- Elemental weaving tests prove exactly five active rune identities per cast, with Spirit/Darkness mutually exclusive; positions/order vary deterministically by seed; two connections, hold growth, switching, completion and burnout are covered.
- Visuals identify whether a result is conceptual, simulated, evaluator-backed, or hardware-verified.
- No claim of Quest hand tracking, live controller input, IK retargeting, physical spell simulation, or production-ready guidance is made without exact source and hardware evidence.

## Suggested implementation order

1. **Implemented foundation:** define engine-neutral spatial observations, target regions, acceptance requirements, and deterministic evaluator. See [Spatial Affordance Evaluation](SPATIAL_AFFORDANCE_EVALUATION.md).
2. Add boundary, timing, decay, cancellation and multi-effector tests.
3. Build a generated SVG/HTML guidance lab from evaluator output (not hand-authored animation).
4. Coordinate MyVR's adapter contract and dependency gate.
5. Add a small MyVR device-independent spatial-target proof.
6. Use the magical school as the flagship authored Experience, with boxing and archery as additional action families.
7. Expand to Physics-backed achieved-state and contact evidence only when the owning Physics API supports it.

The Pages story should be memorable, but every visual must disclose whether it is a real evaluator trace, a deterministic simulation, or a narrative concept. StoryBuilder authors the world; Gestures supplies the action model; MyVR supplies the immersive host; domain authorities own their outcomes.
