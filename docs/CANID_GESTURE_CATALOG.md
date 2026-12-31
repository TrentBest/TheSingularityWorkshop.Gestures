# Canid Gesture catalog

> **Status: executable deterministic CPU reference fixtures.** This catalog provides a stylized fox stride cycle and a resting dog pose. It is a reusable motion example, not a canonical canid armature, production gait, rig retargeter, hierarchy composer, IK solver, or physics model.

## Public procedures

`CanidGestureCatalog` exposes:

- `FoxWalk` (`fox.walk.reference`): five keyframes over normalized phase 0–1. The stride is closed at its endpoints and includes axial body, head/neck, paired fore/hind limbs and paws, and a two-segment tail.
- `FoxLeap` (`fox.leap.reference`): a four-keyframe crouch → airborne tuck → forepaw reach → recovery procedure using the same provisional channels as `FoxWalk`. Its root remains fixed and the final pose returns to the stride reference pose.
- `DogRest` (`dog.rest.reference`): a stable resting pose. It does not wake the dog, schedule behavior, or imply movement.

These fixtures are intentionally modest. The fox cycle demonstrates complementary fore/hind paw phases and body/tail expression. It keeps the root transform fixed: a consumer must supply world displacement, path following, endpoint reversal, foot contact, and achieved movement from its own authoritative systems.

## Provisional named-channel vocabulary

| Channel family | Names | Intended use |
| --- | --- | --- |
| Root / axial body | `root`, `pelvis`, `spine` | Root reference and torso/pelvis expression |
| Head chain | `neck`, `head` | Look direction and head carriage |
| Forelimbs | `forelimb_left`, `forelimb_right` | Upper forequarter articulation |
| Forepaws | `forepaw_left`, `forepaw_right` | Paw placement request |
| Hindlimbs | `hindlimb_left`, `hindlimb_right` | Rear-quarter articulation |
| Hindpaws | `hindpaw_left`, `hindpaw_right` | Hind paw placement request |
| Tail | `tail_01`, `tail_02` | Two independently expressible tail segments |

This vocabulary is a suggested starting point, not a universal schema. Existing feline and rabbit fixtures demonstrate that even related quadrupeds may use different names and additional structures. A concrete asset adapter must map the channels it supports to its own local nodes and report missing required channels; it must not silently assume that every animal has this topology.

The base evaluator interpolates named local transforms independently. It does not compose a parent/child hierarchy, infer a rest pose, retarget between rigs, solve foot-ground contact, or guarantee biologically plausible locomotion. The fixtures use a simple illustrative coordinate convention and are not calibrated measurements.

## Ownership and integration

- **Gestures:** reusable procedure definitions and deterministic reference pose evaluation.
- **Consumer / FSM_API:** intent, behavior state, path progression, playback lifecycle, interruption policy, and concrete rig mapping.
- **Physics / habitat:** contact, support, collision, forces, and achieved root/limb movement.
- **Renderer / Visualize:** hierarchy application, scene manifestation, and observer-relative presentation.
- **StoryBuilder:** canonical scene identities, beats, and visitor journey.

The leap is a requested local-pose sequence only. The consumer owns world trajectory, obstacle clearance, launch/landing timing, contact, support, and the decision to start or interrupt the procedure. It does not claim a successful jump or a collision-free landing. Existing `GesturePlayback` / `GestureSequencePlayback` remain the caller-driven lifecycle tools; no canid-specific behavior state machine is introduced.

The fixtures are useful as a shared vocabulary discussion point for quadruped consumers such as SimpleDemos, but the consumer remains free to map a different asset topology. They do not add a dependency from Gestures to a specific experience.

## Verification

`CanidGestureCatalogTests` verifies the expected channel families, fox stride endpoint closure, deterministic replay, opposed stride phases, and the dog's stable resting pose. These tests establish the fixture's reference-data properties only; they are not gait biomechanics or a rendered animal proof.

Related examples: [Feline fixture](FELINE_ARTICULATED_GESTURE_FIXTURE.md), [Rabbit catalog](RABBIT_ARTICULATED_GESTURE_FIXTURE.md), and [Motion Domain and Divergent Rigs](MOTION_DOMAIN_AND_DIVERGENT_RIGS.md).
