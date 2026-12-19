# Seeded experience-profile sampling

![Living diagram showing how stable identity and an authored experience profile affect a reusable Gesture sample](assets/gesture-data-and-variation.svg)

## Purpose

`GestureExperienceProfile` maps authored parameter ranges to one reproducible `GestureVariation` for an entity. It bridges experience ranges to evaluator variation inputs without changing the ideal Gesture.

## Contract

- The caller authors inclusive minimum and maximum ranges for speed deviation, lateral-offset magnitude, and named-transform translation-amplitude deviation.
- Speed deviation stays in `[0, 1)`, keeping the evaluator's speed multiplier positive.
- Lateral-offset magnitude is finite and non-negative.
- Translation-amplitude deviation stays in `[0, 1)`; each named transform is varied around its first authored translation by a stable channel-specific factor.
- `Sample(identitySeed)` uses fixed integer-mixing algorithms, not runtime `Random`; the same profile and seed return the same values.
- The evaluator combines that profile with the same stable identity seed to derive a repeatable per-transform fingerprint. Do not reroll it per frame.
- Different seeds normally yield different values when a range has nonzero width. A zero-width range always yields its fixed value.
- Sample once for an entity/experience assignment and reuse that `GestureVariation` for its gestures. Use a stable identity or explicitly versioned assignment seed, not a frame counter.

## Coordinated individuality

Two rabbits can execute the same `rabbit.hop` or `rabbit.dig` definition while showing slightly different speed, root drift, and named-channel excursion. This preserves a shared authored procedure while avoiding crowd-wide mechanical sameness. Identity variation is stable across replay and independent of population iteration order.

The profile does not create a new gesture per rabbit. It samples bounded parameters around the same ideal procedure. It also does not claim to fool every observer at every distance; perceptual separation must be measured against the actual rig, animation sampling rate, and rendered population.

## Novice and veteran as authored examples

A novice profile may use wider ranges; a veteran profile may use narrower ranges. Those are caller-authored design choices, not built-in labels or empirical claims. For example, a controlled practice scene could compare:

- Novice illustration: speed deviation range `[0.05, 0.25]`, lateral magnitude range `[0.10, 0.50]`, and translation-amplitude deviation range `[0.08, 0.20]`.
- Veteran illustration: speed deviation range `[0.01, 0.06]`, lateral magnitude range `[0.02, 0.12]`, and translation-amplitude deviation range `[0.01, 0.05]`.

These values are demonstration parameters only. They are not calibrated measurements of martial-arts skill, balance, accuracy, or safety. The profile does not score people or change the ideal Gesture definition.

## Current boundaries

The evaluator currently applies speed, root lateral offset, and stable per-transform translation-amplitude variation. It does not yet perturb joint rotation, solve joint limits, perform hierarchical 3D rig composition, or establish contact/recovery/physical success. The per-transform fingerprint is derived from a stable identity seed and transform name, so the same entity gets the same channel variation when evaluation order changes.

The profile sampler does not own time, the FSM, rendering, or physics. It is a reusable CPU-side data primitive and has no external dependencies.
