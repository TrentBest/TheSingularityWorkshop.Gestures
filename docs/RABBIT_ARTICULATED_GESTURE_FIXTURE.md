# Rabbit articulated Gesture catalog

> **Status: executable, reusable procedure catalog and deterministic CPU reference evaluation.** This proves that Gestures can publish rabbit-specific named local-transform procedures. It is not a canonical rabbit armature, parent/child hierarchy, rig adapter, IK system, physically solved gait, excavation solver, or native Bunnies runtime integration.

## Why this exists

The first Bunnies exhibit model gained four limbs, but its generic alternating quadruped cycle read as dog-like. A rabbit needs a different movement signature: gathered hindquarters, hindlimb-dominant launch, compact airborne tuck, forepaw-first contact request, hindquarters following through, and a low settled crouch. Digging needs a separate forequarter-driven procedure rather than borrowing a locomotion cycle.

The public `RabbitGestureCatalog` currently exposes:

- `rabbit.listen`: settled body and paws with independently expressive left/right ears.
- `rabbit.hop`: five authored phases—gather, launch, flight, forepaw contact request, and settle.
- `rabbit.dig`: one alternating forepaw stroke—brace, reach, rake, release, and reset. Bunnies can repeat the stroke while its own behavior authority remains in a digging state.

The catalog is defined in source, not hidden in test-only fixture builders. `RabbitGestureCatalogTests` checks the public definitions, digging limb alternation, phase continuity, and identity variation.

## Seeded individual motion

`GestureVariation.MaximumLocalTranslationAmplitudeDeviation` adds bounded per-transform amplitude variation around each named transform's first authored translation. The evaluator derives a stable channel value from the playback identity seed and transform name. The same identity, procedure, time, and variation reproduce the same pose; a different identity can express a subtly different excursion.

This is intentionally not a per-frame random draw. Do not feed a changing tick or render-frame value as the identity seed. A stable rabbit identity (optionally combined with a versioned procedure assignment key) produces a persistent movement fingerprint. `GestureExperienceProfile` can author bounded speed, lateral-offset, and local-translation-amplitude ranges.

The variation currently affects speed, root lateral offset, and named-transform translation amplitude. It does not yet perturb joint rotation, solve joint limits, add procedural secondary motion, or provide a full 3D rig hierarchy. Keep ranges small and validate against the actual rabbit asset; no one set of amplitudes is asserted to be biologically calibrated.

## Provisional transform vocabulary

The catalog uses names including `root`, `pelvis`, `spine`, `head`, `left_ear`, `right_ear`, `shoulder_left`, `shoulder_right`, `forelimb_left`, `forelimb_right`, `forepaw_left`, `forepaw_right`, `hindlimb_left`, `hindlimb_right`, `hindpaw_left`, `hindpaw_right`, and `tail`.

These names are procedure-local transform identities, not a universal skeleton schema, anatomical hierarchy, rest/bind pose, coordinate standard, or asset compatibility contract. The current evaluator interpolates named local transforms; it does not compose a 3D parent/child rig. The Bunnies adapter and eventual armature owner must validate real asset mappings and report unsupported channels rather than silently dropping them.

## Digging is not yet tunneling

A repeated `rabbit.dig` procedure provides the motion request for a digging rabbit. It does not create a tunnel, displace soil, deform terrain, establish a burrow entrance, or prove paw/ground contact. Those are Bunnies habitat and Physics responsibilities. A tunnel should emerge from accumulated, spatially grounded excavation work, with a persistent burrow model—not from moving a rabbit mesh below the meadow.

## Ownership and next integration

- **SingularityBunnies / FSM_API:** authoritative rabbit intent, locomotion, attention, motivation, and the decision to begin/repeat/interrupt digging.
- **Gestures:** reusable ideal procedures and deterministic reference evaluation.
- **Bunnies consumer adapter:** maps procedure transform identities to the concrete rabbit rig and drives evaluation from FSM_API-owned intent/phase.
- **Physics / habitat:** contact, support, impulses, soil displacement, excavation, and achieved movement.
- **Renderer / Visualize:** observer-tier representation and scene manifestation.
- **StoryBuilder:** field-station identity, visitor route, burrow reveal, and scene/beat canon.

The fixture deliberately does not add a Bunnies dependency to Gestures. The next integration proof is an explicit Bunnies consumer mapping and a shared authoritative pose path; the current browser exhibit still runs its own separate JavaScript simulation and is not yet driven by this catalog.
