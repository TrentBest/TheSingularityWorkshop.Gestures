# Rabbit articulated Gesture fixture

> **Status: executable evaluator fixture.** This proves that the Gestures reference evaluator can carry a rabbit-specific named local-transform vocabulary. It is not a canonical rabbit armature, parent/child hierarchy, rig adapter, IK system, or physically solved gait.

## Why this fixture exists

The first Bunnies exhibit model gained four limbs, but its generic alternating quadruped cycle read as dog-like. A rabbit needs a different movement signature: gathered hindquarters, hindlimb-dominant launch, compact airborne tuck, forepaw-first contact, hindquarters following through, and a low settled crouch.

The executable fixture is `RabbitGestureFixtureTests`:

- `rabbit.listen` holds the body and paws settled while left and right ears assume distinct poses.
- `rabbit.hop` evaluates five normalized phases: gather, launch, flight, forepaw contact, and settle.
- The replay test verifies deterministic evaluation for the same identity seed and bounded variation settings.

## Provisional transform vocabulary

The fixture uses `root`, `pelvis`, `head`, `left_ear`, `right_ear`, `forepaw_left`, `forepaw_right`, `hindlimb_left`, `hindlimb_right`, `hindpaw_left`, `hindpaw_right`, and `tail`.

These are consumer-fixture names only. They do not define a universal skeleton schema, anatomical hierarchy, rest/bind pose, coordinate standard, or asset compatibility contract. The current `GestureEvaluator` interpolates named local transforms; it does not compose a 3D parent/child rig. The Bunnies adapter and eventual armature owner must validate real asset mappings.

## Ownership and next integration

- **SingularityBunnies / FSM_API:** authoritative rabbit intent, locomotion phase, attention, and independent ear state.
- **Gestures:** reusable ideal procedures and deterministic reference evaluation.
- **Bunnies consumer adapter:** maps provisional procedure transform identities to the concrete rabbit rig.
- **Physics:** contact, impulses, balance, constraints, and achieved movement.
- **Renderer / Visualize:** observer-tier representation and scene manifestation.

The fixture deliberately does not add a Bunnies dependency to Gestures. It is a first evaluator proof, not native FSM_API integration or browser-exhibit parity. The next proof is an explicit consumer mapping against the actual rabbit asset, then a complete native pipeline test that keeps requested Gesture pose separate from achieved physical state.
