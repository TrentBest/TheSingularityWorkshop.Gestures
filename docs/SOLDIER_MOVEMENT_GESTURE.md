# Soldier Movement Gesture — reusable procedure catalog

> **Status:** executable public catalog and deterministic CPU reference tests. The procedures describe requested motion; they do not own tactical decisions, formation state, physical movement, weapon outcomes, or achieved contact.

## What the catalog represents

`SoldierGestureCatalog` exposes four reusable procedures:

- `soldier.tactical-advance`: controlled forward advance with provider-defined `weapon-support` and `weapon-control` semantic anchors.
- `soldier.march`: alternating foot phases with reciprocal arm swing.
- `soldier.controlled-halt`: deceleration into a stable feet-together pose.
- `soldier.salute`: right-hand raise, hold, and return.

The transform names are procedure-local vocabulary, not mandatory package-wide bone or equipment standards. A consumer maps them to its actual rig and provider-owned anchors. The catalog deliberately does not define squad formations or a universal humanoid skeleton.

## What evaluation means here

The reference evaluator interpolates authored local transforms and can apply bounded, stable identity-derived variation. It does not integrate root locomotion, enforce foot planting, solve balance, detect obstacles, resolve weapon collisions, validate contact, or decide whether a soldier is authorized to perform the procedure.

A consuming simulation owns the next steps:

1. raWWar / the consuming Experience selects the procedure from orders, formation, tactical state, and soldier intent.
2. The consumer validates the soldier's rig and any provider-defined anchor mapping.
3. The host advances the procedure using its own clock and interruption policy.
4. Physics and the owning simulation determine locomotion, collision, contact, equipment state, and consequences.
5. The consumer retains the stable soldier identity and procedure phase through formation changes and observer-fidelity transitions.

## Coordinated individuality

A cohort can share one ideal march procedure while each soldier's stable identity seed gives its named channels a bounded motion fingerprint. This avoids identical mechanical copies without inventing a different procedure for each soldier. Variation is not rerolled per frame and does not replace formation cohesion policy. The existing `MarchingCohesionProgression` remains a separate intent/variation progression primitive; the consuming simulation decides when a completed step boundary permits a tighter profile.

## Verification

`SoldierGestureCatalogTests` verifies the public procedure identities, provider-defined tactical anchors, alternating march phases, controlled halt, salute return, and stable per-identity variation. The earlier `SoldierMovementGestureTests` remains as a regression for the rig-independent tactical-advance contract and cohort progression.

From the repository root with the .NET 10 SDK:

```bash
dotnet test TheSingularityWorkshop.Gestures.slnx --configuration Release --filter FullyQualifiedName~SoldierGestureCatalogTests
```

This is a small reusable motion vocabulary, not a complete soldier controller, tactical AI, marching formation solver, or physics simulation.
