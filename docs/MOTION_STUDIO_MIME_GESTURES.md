# Motion Studio Mime Gesture Catalog

**Status:** five source-backed deterministic CPU procedures and a focused test suite are implemented on `development`. The catalogue is a procedure/evaluation proof, not a finished mime character, rig, collision scene, elevator simulation, rope solver, or immersive Motion Studio.

## The first repertoire

The public source entry point is `MotionStudioMimeGestureCatalog`. Each `MotionStudioMimeProcedure` pairs an immutable `GestureDefinition` with ordered normalized performance phases. The five stable IDs are:

| Gesture ID | Authored beats | Semantic anchors / lesson |
|---|---|---|
| `mime.wall-resistance` | approach → palms-find-plane → compress → recoil → inspect | `wall.surface`, `wall.contact-left`, `wall.contact-right`; a boundary may exist even when its surface is invisible |
| `mime.elevator-ride` | enter → brace → rise → float-at-stop → exit | `lift.platform`, `lift.threshold`, `lift.stop`; the host must supply the platform and actual elevation |
| `mime.invisible-box` | discover-corner → trace-edge → test-lid → climb-in → trapped-look → escape | `box.corner-a/b/c/d`, `box.top`, `box.interior`; spatial extent and containment |
| `mime.rope-balance` | reach-for-rope → grip → tension-test → balance → recover → release | `rope.anchor-a/b`, `rope.hand-grip-left/right`, `rope.support-path`; a constrained path is not a free hand trajectory |
| `mime.digital-elevator-glitch` | call-lift → doors-open-sideways → step-through → rise-without-moving → arrive-upside-down → politely-reset | `lift.platform`, `lift.frame`, `observer.up`; intentionally absurd observer-frame theatre |

The last procedure is deliberately absurd: the mime performs an elaborate "elevator ride" while its local root remains stationary. It is a theatrical gag about observer frames, not a simulated coordinate-system defect or an actual lift.

## Source and evaluation contract

- `MotionStudioMimeGestureCatalog.All` exposes the five procedures in stable ordinal Gesture-ID order.
- `MotionStudioMimeProcedure.Gesture` is an ordinary immutable `GestureDefinition`; no second animation runtime is introduced.
- `MotionStudioMimeProcedure.Phases` names the authored beats over normalized progression [0, 1].
- Every transform channel is provider-local. The names are not a universal humanoid skeleton.
- Anchors are semantic attachment points relative to named provider-owned transforms. They are not resolved world positions.
- The existing `GestureEvaluator` remains the CPU reference. `GestureMotionTraceSampler` supplies solid local-pose snapshots and one local trajectory per named transform.

Example:

```csharp
using TheSingularityWorkshop.Gestures;

var procedure = MotionStudioMimeGestureCatalog.WallResistance;
var trace = GestureMotionTraceSampler.Sample(
    procedure.Gesture,
    durationSeconds: 1.2d,
    sampleCount: 61,
    identitySeed: 0xC0FFEEUL);

var phases = procedure.Phases;
var handTrail = trace.TracksByTransform["left_hand"];
```

The trace is requested local motion. It is not a world-space path, rig hierarchy, contact observation, or proof that a wall stopped the performer.

## Evidence and limits

`MotionStudioMimeGestureCatalogTests` verifies:

- stable catalogue identities and ordered phase coverage;
- anchor-parent channel availability in the authored keyframes;
- deterministic repeated sampling and exact pose/track parity;
- wall-plane hand placement and compression pose;
- elevator brace/float articulation while keeping world/platform movement outside the Gesture;
- box-folding posture;
- two-hand rope-grip channels and the provider-supplied support-path anchor;
- the stationary-root digital-elevator gag.

Run the focused suite with the .NET 10 SDK:

```bash
dotnet test TheSingularityWorkshop.Gestures.slnx --configuration Release --filter FullyQualifiedName~MotionStudioMimeGestureCatalogTests
```

A passing test proves the catalogue data and CPU evaluator behavior exercised by that test. It does not prove a rig mapping, physical balance, collision, a moving lift, rope tension, device tracking, browser rendering, or a live 3D scene.

## Integration ownership

| Concern | Owner |
|---|---|
| Reusable procedure definitions, authored phases, deterministic local-pose evaluation and trace data | Gestures |
| Canonical performer identity, character record, dialogue, scene/beat IDs, chronology and visitor route | StoryBuilder |
| Rig topology, anchor resolution, coordinate conversion, input capture and session lifecycle | Provider / host |
| Collision, contact, support, force, balance consequences and achieved physical state | Physics |
| Observer-relative visibility and fidelity choice | Renderer |
| GPU-facing manifestation, 3D trails, ghost poses and diegetic inspection | Visualize |
| Accessible semantic controls, captions and reduced-motion interaction | GUI / host |

The catalogue intentionally does not assign a canonical character name or story chronology. Continue coordinating with [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) before canonizing the performer. The broader exploratory concept and travelling-circuit proposal remain in [Workshop Mime Circuit](WORKSHOP_MIME_CIRCUIT.md).

## Visitor design constraints

The performance should read silently before optional audio; support captions/transcripts, keyboard interaction, pause/reset, reduced motion, and safe opt-out. Do not require pointer lock or rapid reactions. Failed attempts should be playful, reversible experiments. Never use forced camera movement, flashing, or startling audio as the punchline.
