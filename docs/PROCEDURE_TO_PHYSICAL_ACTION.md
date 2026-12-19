# From Gesture Procedure to Physical Action

> **Status: architectural direction and research contract.** This document explains the intended breadth of Gestures and the proposed connection to physical simulation, interaction guidance, and gameplay. It does not claim that the current CPU evaluator already computes joint dynamics, contact, damage, player-input recognition, or weapon accuracy.

## The contribution: a coherent system built from proven techniques

Gestures is not presented as a replacement for biomechanics, robotics, kinematics, inverse kinematics, motor control, animation, or classical mechanics. Those fields provide established methods, mathematical tools, empirical findings, and validation techniques.

The Workshop contribution is the proposed unifying abstraction: describe an action as a reusable, parameterized, time-dependent procedure; evaluate the intended articulated configuration; preserve stable individual differences; connect that intent to authoritative physical realization; and expose the result as actionable choices to a player or agent.

The engineering strategy is to optimize and compose proven techniques around a consistent contract. Every claim should identify whether it is established mathematics, an implemented optimization, a research hypothesis, or a future integration. Novelty and historical-priority claims require literature review and independent scrutiny.

## Four connected but distinct layers

1. **Procedure and intent — Gestures.** What action is being attempted? Which body or mechanism features participate? What are the target configurations, semantic anchors, timing, roles, and allowed variation?
2. **Articulated realization — Physics and the target model.** Given mass, inertia, constraints, forces, contacts, and environment, what motion is physically achieved?
3. **Outcome and material response — Physics plus material/damage authority.** What loads, deformation, fracture, penetration, or other consequences follow under the chosen material and damage model?
4. **Choice and presentation — host gameplay, input, Renderer/Visualize, and GUI.** What can the player do now, what feedback is useful, and how is authoritative state communicated?

Gestures should provide a precise handoff, not absorb every neighboring responsibility into one package.

## A pose is a configuration, not a complete physics state

A pose describes configuration. For an articulated system, generalized coordinates can be represented as a vector:

\[
q(t) = [q_1(t), q_2(t), \ldots, q_n(t)]^T
\]

A time-varying procedure may also define or derive velocity and acceleration:

\[
\dot q(t), \qquad \ddot q(t)
\]

For a rotational joint, the configuration may be an angle or orientation; its motion has angular velocity and angular acceleration. For translation, the corresponding quantities are position, velocity, and acceleration. These are kinematic quantities. They do not, by themselves, specify the force required to produce the motion.

A dynamics model additionally needs physical properties and constraints. A familiar rigid/articulated-body form is:

\[
M(q)\ddot q + C(q,\dot q) + g(q)
= \tau + J(q)^T\lambda
\]

Here the mass/inertia matrix, velocity-dependent terms, gravity, applied generalized forces/torques, and constraint reactions all matter. This equation is a standard mechanics formulation, shown as an architectural reference—not an equation implemented by the current Gesture evaluator.

The important design idea is that a procedure can be associated with a *point-by-point articulated motion description*: target joint configuration over time, and, where the interpolation and continuity contract permits, velocity and acceleration information or bounded estimates. Physics can then combine that description with actual body properties, applied forces, contacts, and constraints. We must not infer a valid acceleration at a discontinuous keyframe or silently turn a target pose into a physical force.

**Proposed future contract:** distinguish desired joint state, measured/achieved joint state, and the force/torque/constraint data that Physics actually computes. Each channel declares units, coordinate frame, reference point, time basis, and whether it is a target, observation, or physical result.

## Soccer: a kick is a whole-body procedure, not a ball impulse

The initial source-backed SoccerGestureCatalog now includes a grounded pass, a stronger shot, a high chambered kung-fu kick, face-protection and hands-up defensive responses, plus separate grounded-pass and lofted-shot ball-intent trajectories. A kick is authored as a distinct articulated procedure with independent tracks for the support foot/leg, striking leg and foot, pelvis, torso, arms, and head. A pass, driven pass, shot, volley, header, clearance, bicycle/scissor kick, and stylized kung-fu kick should have different mathematical motion signatures and different contact windows. The ball may also be represented by its own trajectory/procedure, but the gesture describes intended motion and contact—not a force value or a guaranteed ball outcome.

The source-backed procedures expose named foot-contact anchors and normalized action phases so the consumer can identify the intended contact window. The throw-in has two hand-release anchors and a synchronization requirement. Physics resolves actual foot/ball contact, contact normal, effective mass/inertia, impulse, friction, rebound, collision, and the achieved ball trajectory. The match consumer uses those observations to decide whether the attempt was a pass, shot, deflection, foul, stoppage, or restart. A player struck or threatened by the ball may select a separate face-protection/flinch, hands-up guard, duck/turn-away, recoil, stumble, and recovery procedure. The match consumer decides what the player perceived and whether the rules award a foul or throw-in; Physics supplies the contact and out-of-bounds evidence.

The point-by-point trace contract is implemented as a CPU inspection product. It makes these trajectories inspectable, but it does not yet compute world-space contact or physical impulse. See [Gesture Motion Traces](GESTURE_MOTION_TRACES.md) and [soccer consumer contract #48](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/48).

## Why this can lead to material-aware damage

Once the simulation has authoritative contact forces, impulses, relative velocity, geometry, and material properties, a separate damage/material model can evaluate consequences. Depending on the chosen fidelity, that may include stress and strain, yield or fracture criteria, deformation, fatigue, penetration, or stylized hit-point/health rules.

A Gesture does not decide that a limb breaks because a pose looks extreme. A material model does not decide that a player successfully performed a combo because two input prompts were displayed. The responsible simulation evaluates actual loads and contact; the damage/gameplay authority applies the selected material and game rules.

This supports different authored styles without confusing them with physical truth:

- **Physically grounded:** outcomes follow the selected material and dynamics models within their validated range.
- **Hollywood stylized:** authored exaggeration and forgiving presentation can sit above a consistent physical event record.
- **Extreme fighting-game stylized:** explicit hit zones, combo windows, launch responses, and damage multipliers may intentionally depart from realistic biomechanics.

The same procedure vocabulary can support all three. The style policy and outcome rules are explicit consumer choices, not hidden changes to the base equations.

## Gestures as a guide to what the player can do

A second major use is to make physical interaction legible at the moment of choice. Gestures can describe an action's semantic anchors, participating effectors, ordered phases, timing windows, and completion evidence. A host can turn that description into diegetic or HUD guidance: where to place a hand, which control to press, what to move toward, and what movement is expected.

### Example: the synchronized hidden-panel mechanism

A panel has two activation anchors. The interaction procedure describes:

- left hand to activation point A;
- right hand to activation point B;
- both effectors must be in valid contact/activation range;
- both trigger inputs must occur within a declared synchronization tolerance;
- the host reports the input timing difference and whether the attempt met the rule;
- Physics or the mechanism simulation resolves the resulting push and panel motion.

For a strict puzzle, the allowed trigger-time difference may be one simulation tick (or another explicitly defined exact-synchronization rule). A small mismatch fails or produces insufficient coordinated effort. For a lever, the timing window can be more forgiving: both hands grip their anchors, and the triggers may be accepted within a larger configured interval. Pulling the lever can restore the panel.

Gestures describes the action choreography and the spatial/timing cues. The input system owns device/button mapping and timestamps; the host owns interaction state and puzzle rules; Physics owns forces, contact, and resulting mechanism motion. The browser or GUI merely communicates the currently relevant cues.

### Example: a lever noticed in the environment

An attention/interaction system can determine that a lever is relevant and sufficiently salient to offer. The host then asks for the matching procedure. The player sees or senses the hand placement and pull direction; if both hands are required, the cue shows both. Once the actual input and interaction conditions are satisfied, the mechanism simulation determines whether the lever moved and what it activated.

This makes the gesture a *choice surface*: the player can understand available actions quickly without reading a static menu of abstract commands.

### Example: hand-to-hand combat

A combat host can expose target zones and action affordances: foot targets for kicks, hand targets for punches, and defensive or evasive options. Gestures can describe the attacker's movement procedure, intended contact region, timing, and required body configuration.

But the attack is not automatically a hit because a cue was selected. The host and Physics must account for reach, actual contact, obstruction, guard, dodge, relative motion, and collision outcome. A blocked or evaded attack remains a valid attempted procedure with a different outcome. A fighting-game ruleset may then transform that outcome into its own explicit damage, stun, combo, or launch response.

## Skill, experience, and accuracy: variation as a measurable envelope

A shared ideal procedure can be performed with different levels of consistency. The intended model is not simply “novice gets random noise.” A stable profile can influence bounded distributions for timing, joint target error, angular alignment, movement speed, tremor, coordination, and recovery—once each channel is explicitly modeled and validated.

For a firing example, the weapon's result can depend on the shooter's achieved pose at the firing event: muzzle orientation, support-hand placement, body stability, target alignment, and the weapon/host's own ballistic model. A veteran may have a narrow but nonzero error distribution; a novice may have a wider distribution. Both can miss. The target and projectile outcome remain owned by the authoritative game/physics model.

The current implementation is narrower: the experience-profile sampler bounds speed and root lateral-offset channels. It does **not** yet model per-joint competence, aim error, weapon accuracy, or skill-driven articulation. Those are proposed next layers, not current guarantees.

To validate such a system, tests should hold the ideal procedure, target, weapon, environment, and random seed policy fixed while varying only one declared skill parameter. Reports should separate pose error, angular error, timing error, contact success, and final outcome. This makes the effect explainable and measurable rather than an arbitrary “skill bonus.”

## Current implementation versus the direction

| Capability | Current status |
|---|---|
| Normalized keyframed Gesture data and deterministic CPU pose evaluation | Implemented and tested |
| Semantic anchors and provider offer filtering | Implemented foundations; target resolution remains consumer-owned |
| Stable bounded speed and root lateral variation | Implemented baseline |
| Joint hierarchy, general IK, physically solved articulated dynamics | Research prototypes / future integration; not a production solver |
| Per-joint velocity/acceleration channels with validated continuity semantics | Contract research; not current evaluator output |
| Force/torque handoff and authoritative contact outcomes | Physics integration boundary documented; not a complete runtime bridge |
| Material-aware damage and breakage | Owned by Physics/material/gameplay systems; not implemented in Gestures |
| Engine-neutral action-procedure definitions (ordered phases, effectors, anchors, progression windows, host evidence keys, and synchronization groups) | Implemented immutable definition contract; no device capture, trigger evaluation, or completion adjudication |\n| Player-facing hand placement, synchronized button choreography, combat affordance cues | Definition foundations implemented; host input/guidance runtime and consumer presentation remain future work |
| Skill-conditioned joint-level accuracy and firing dispersion | Future research; current sampler does not implement it |

## Implemented action-procedure definition foundation\n\n`GestureActionProcedure` is an immutable, version-labeled definition containing contiguous ordered `GestureActionPhase` entries. Each phase identifies an effector, semantic anchor, normalized availability interval, and opaque host-defined completion-evidence key. Optional `GestureActionSynchronizationGroup` records identify two or more phases whose host-reported trigger timestamps must later be compared against a declared maximum skew (nanoseconds). The definition validates unique identities, order, windows, group membership, and references.\n\nThis is deliberately **not** an action runtime: it does not capture input, map buttons/devices, compare trigger timestamps, track interaction state, or assert success. Those observations and rules remain host-owned; Physics remains authoritative for contact and achieved movement.\n\n## Proposed development sequence

1. **Establish the action-procedure definition contract:** implemented foundations now represent ordered phases, semantic effectors/anchors, normalized availability windows, opaque host completion-evidence keys, and groups with maximum trigger skew. Next: define host observation/event records and a deterministic evaluation lifecycle for completion, interruption, blocking, and expiry. Keep device mappings in the host.
2. **Define articulated kinematic channels:** joint configuration, units, frames, velocity/acceleration semantics, continuity flags, and target-versus-observed distinction.
3. **Validate simple reference procedures:** a two-hand panel push, a two-hand lever pull, and one locomotion or weapon-aim example, with deterministic traces and boundary tests.
4. **Build the Physics adapter with Physics owners:** map procedure targets into the appropriate controller/constraint interface; return achieved state and contact observations without creating a second physics solver in Gestures.
5. **Add skill envelopes one channel at a time:** timing, pose, angular alignment, stability, and coordination; prove stable identity, boundedness, reproducibility, and measured effect.
6. **Connect material/damage models downstream:** compare physical and explicitly stylized policies using the same event evidence.
7. **Create the Motion Studio experience:** let visitors inspect an action, see the required hand/body placement, try timing windows, compare novice/veteran envelopes, and inspect requested-versus-achieved motion with provenance labels.

## StoryBuilder and Pages boundary

StoryBuilder authors the scene, character, narrative stakes, continuity, and visitor journey. Gestures owns the procedure definitions, mathematical model, evaluator, and evidence. Physics owns physical realization and material response. The host Experience owns interaction rules and input mapping. Renderer/Visualize own observer-relative representation.

The proposed Motion Studio sequence is an arrival in a mechanism or training chamber, a guided two-hand panel interaction, a lever return, a combat/aiming demonstration, and an evidence gallery showing how the same procedural idea scales from a single actor to a coordinated population. StoryBuilder should author the narrative beats and canonical references; this repository should supply real evaluator traces and clearly labeled research visualizations. The scene must not imply that unimplemented Physics, damage, input, or joint-skill features already work.

## References and related contracts

- [General Theory of Procedural Gesture](GENERAL_THEORY_OF_PROCEDURAL_GESTURE.md)
- [Articulated Motion Contract Proposal](ARTICULATED_MOTION_CONTRACT_PROPOSAL.md)
- [Physics motion handoff](PHYSICS_MOTION_HANDOFF.md)
- [Gesture Data Model](DATA_MODEL.md)
- [Gesture evaluation lifecycle](GESTURE_EVALUATION_LIFECYCLE.md)
- [Gestures domain map](GESTURES_DOMAIN_MAP.md)
- [StoryBuilder Workshop universe coordination](https://github.com/TrentBest/StoryBuilder/issues/21)
