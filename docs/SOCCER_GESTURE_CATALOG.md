# Soccer Gesture Catalog — distinct strikes, reactions, and ball intent

**Status:** initial source-backed CPU procedure catalog and tests are implemented. The field, match, tactics, referee decisions, Physics outcomes, and stadium experience remain consumer/owner integrations.

## Why this belongs in Gestures

A soccer action is not a label applied to one generic leg swing. The whole body participates: support foot, striking leg/foot, pelvis, torso, head, and arms all follow coordinated but independently addressable tracks. Different actions should have different movement signatures and contact windows.

The initial catalog deliberately uses provider-friendly semantic transform names. These are not a universal humanoid skeleton or a claim that every soccer rig uses the same topology. The consuming Experience maps the names to its own rig.

## Implemented player procedures

| Gesture ID | Intended movement |
|---|---|
| soccer.pass | Grounded inside-foot pass, planted support foot, compact follow-through |
| soccer.shot | Larger backswing and stronger whole-body drive |
| soccer.kung-fu-kick | High chambered martial-arts kick, guard, extension, counterbalance and retraction |
| soccer.face-protection | Protective flinch: head ducks while both forearms rise toward the face |
| soccer.hands-up-guard | Two-handed raised guard after a perceived close-range threat |\n| soccer.throw-in | Two-handed overhead setup, release and follow-through |\n| soccer.recoil | Brief backward recoil and protective arm response |\n| soccer.stumble-recovery | Counter-swinging balance recovery and corrective step |

The pass and kung-fu kick are intentionally very different: at the representative contact phase, the pass foot stays near ground level while the martial-arts kick extends high. A consumer can sample both and compare their individual point trajectories.

## Implemented ball-intent procedures

| Gesture ID | Intended trajectory |
|---|---|
| soccer.ball-ground-pass-intent | Low, grounded forward path |
| soccer.ball-lofted-shot-intent | Lofted path with a high apex and descent |

Pass, shot, and kung-fu procedures also expose semantic foot contact anchors and ordered action phases with explicit normalized contact windows. Throw-in exposes left/right release anchors and a synchronization group so the host can compare two-hand release timestamps within a declared tolerance. These are desired effector windows and evidence keys; the host supplies observations and Physics supplies physical outcomes.\n\nThese are desired ball-path envelopes, not physical ball simulation. Physics remains authoritative for contact geometry, effective mass/inertia, impulse, gravity, drag, friction, bounce, collision, and achieved ball position/velocity. The player kick procedure expresses intended articulation and timing; Physics calculates the actual force/impulse and result. A requested ball path is a target for evaluation, not proof that the kick achieved it.

## Individual motion ranges

The new per-track profile can bound tempo, phase/lead-lag, and translation amplitude independently. A support foot can remain tightly aligned to its planted ideal while a striking foot gets a wider timing/excursion envelope. Each track's deterministic samples derive from stable transform identity and the playback channel seed. The evaluator exposes the effective progression for each point; no frame-rerolled jitter is introduced.

The match consumer owns player skill, perception, action selection, legal/illegal contact, foul decisions, throw-ins, stoppages, and restarts. It can use Physics observations (including ball/face contact and out-of-bounds state) to select a response procedure and determine the rules outcome.

## Defensive response sequence

The current face-protection, hands-up, recoil, and stumble-recovery procedures provide the first visible response vocabulary. The throw-in procedure supplies the player's overhead restart motion once the match consumer selects that restart. A complete match consumer can sequence them with further procedures such as duck/turn-away and return-to-play. Gestures does not decide that a foul occurred; it supplies the body response after the consumer interprets the observation.

## Inspection and visualization

Use GestureMotionTraceSampler to get:
- solid evaluated pose snapshots for translucent/ghosted configurations;
- one local-space track for each named point;
- global gesture progression and per-track progression for every trace point.

Renderer/Visualize owns local-to-world composition after the provider mapping, stable distinct trail colors, 3D line/tube manifestation, pose ghost density/compositing, and observer-relative fidelity. Gestures does not create a parallel renderer. The trace remains requested local motion until the consumer/Physics handoff proves world-space and achieved-state semantics.

## Verification

SoccerGestureCatalogTests verifies catalog identities, the distinct grounded-pass versus high kung-fu-kick signature, the larger shot backswing, face-protection/guard response, overhead throw-in, recoil/recovery, contact anchors/windows, synchronized two-hand release, grounded versus lofted ball intent, and independent per-point trace availability.

Run from the repository root with the .NET 10 SDK:

~~~bash
dotnet test TheSingularityWorkshop.Gestures.slnx --configuration Release --filter FullyQualifiedName~SoccerGestureCatalogTests
~~~

This is a procedure catalog and reference evaluator fixture—not a complete soccer controller, match engine, referee, ball solver, or live stadium experience.
