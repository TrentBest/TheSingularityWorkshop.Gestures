# Workshop Mime Circuit — exploratory design and first Gesture catalogue

**Status: exploratory design plus a source-backed CPU procedure catalogue; not StoryBuilder canon or a finished 3D experience.** This document commissions a distinctive mime performer for the Motion Studio and records the reusable procedure repertoire. Canonical performer identity, dialogue, scene/beat IDs, and route remain StoryBuilder-owned.

## The big idea

The Workshop has a traveling mime tradition. Each destination features a different performer—not a duplicated mascot—whose physical comedy exposes a rule of that domain. The performer can inhabit the scene, appear on a monitor, emerge from a reflection, be projected into a machine, or exist at another scale. Their form should fit the local domain: humanoid, creature, mechanism, crowd, or something stranger.

The recurring visual language is silent physical comedy; the recurring conceptual language is **digital reality has rules**. An apparently invisible prop is not automatically magic. It may be a collision boundary, an affordance, a route constraint, a trigger, an observer-dependent representation, a permission boundary, or an absent object the mime is theatrically pretending to hold. The gag becomes memorable when the visitor can discover which.

The first encounter belongs in Gestures. The mime performs, invites the visitor to try, and lets the visitor inspect the requested procedure and its evidence. The experience should make three things legible:
1. **Intent:** what the performer is trying to do.
2. **Evaluated procedure:** the deterministic pose/configuration Gestures requests at a given time.
3. **Achieved outcome:** what Physics or another authoritative domain actually confirms.

Never imply that a requested pose proves contact, collision, balance, support, or successful interaction.

## First performer: Motion Studio mime

A deliberately theatrical, highly expressive performer with a crisp silhouette and readable hands/arms. Its exact canonical name, appearance record, voice, backstory, and place in chronology must come from StoryBuilder. Until then, call it *the Motion Studio mime* in technical material only.

The performer is not a generic looping humanoid. It is an actor for small, inspectable procedures. Use named transform channels that a provider can map to a suitable rig. A conventional humanoid is one possible presentation target, not a universal Gestures topology.

### Starter repertoire

The following are proposed stable procedure IDs, not published APIs. The transform names are provisional provider-local identities. Anchors describe semantic intent; they do not establish world-space positions or a universal skeleton.

| Procedure | Phases | Provisional transform channels | Semantic anchors / lesson |
|---|---|---|---|
| `mime.wall-resistance` | approach → palms-find-plane → compress → recoil → inspect | root, pelvis, spine, head, left_hand, right_hand, left_elbow, right_elbow | `wall.surface`, `wall.contact-left`, `wall.contact-right`; a boundary can be real even when its surface is invisible |
| `mime.elevator-ride` | enter → brace → rise → float-at-stop → exit | root, pelvis, spine, head, left_hand, right_hand, left_foot, right_foot | `lift.platform`, `lift.threshold`, `lift.stop`; a trigger and moving platform explain the apparent invisible elevator |
| `mime.invisible-box` | discover-corner → trace-edge → test-lid → climb-in → trapped-look → escape | root, spine, head, left_hand, right_hand, left_foot, right_foot | `box.corner-a/b/c/d`, `box.top`, `box.interior`; the mime teaches spatial extent and affordance boundaries |
| `mime.rope-balance` | reach-for-rope → grip → tension-test → balance → recover → release | root, pelvis, spine, head, left_hand, right_hand, left_foot, right_foot | `rope.anchor-a/b`, `rope.hand-grip-left/right`, `rope.support-path`; a constrained path is not the same thing as a free hand trajectory |
| `mime.digital-elevator-glitch` | call-lift → doors-open-sideways → step-through → rise-without-moving → arrive-upside-down → politely-reset | root, spine, head, left_hand, right_hand, left_foot, right_foot | `lift.platform`, `lift.frame`, `observer.up`; a comic presentation gag about frame/observer mismatch, not a claim of a real coordinate bug |
| `mime.gravity-receipt` | mime-floats → notices-invoice → reads-fine-print → gravity-reasserts → bows-to-floor | root, pelvis, spine, head, left_hand, right_hand, left_foot, right_foot | `gravity.reference`, `floor.support`, `receipt.hand`; the mime theatrically discovers that a force model has terms and consequences |

### Comedy beats worth pursuing

- **Invisible wall:** the mime leans, slides a palm along the plane, finds a corner, polishes a tiny window in it, then tries to walk through the window and bonks the still-solid boundary. The visitor can reveal the collision/affordance boundary with a diegetic instrument.
- **Invisible elevator:** the mime steps into a marked footprint, presses an imaginary button, rises with knees and stomach lagging behind, arrives, waits for a door that opens in the wrong direction, then exits into the same room at a different elevation. The lift must be a real host/Physics/scene mechanism before the elevation is described as achieved.
- **Invisible box:** the mime traces four corners, discovers the box is too small, folds itself into it, then cannot find the exit because it has drawn the door on the outside. The box can be a real interaction volume or explicitly a theatrical prop.
- **Rope:** the mime pulls an imaginary rope; the far end pulls back. It ties a knot in empty space, hangs a coat on it, then walks along the rope like a tightrope walker. The rope path/anchors must be supplied by the environment if the visitor is asked to rely on it.
- **Digital reality gag — frame mismatch:** the mime grabs a rope in one coordinate frame; from another observer it appears to be holding a tiny rope in the distance. A diagnostic view reveals that the two are not the same frame. Do not silently correct or conflate frames.
- **Digital reality gag — save-point etiquette:** the mime performs an elaborate death-defying fall, lands in a perfectly theatrical pose, notices a checkpoint marker, gets up, walks back, and repeats the fall with increasingly ridiculous flourishes. This is presentation until an actual host/session lifecycle owns checkpoint semantics.
- **Digital reality gag — invisible door permissions:** the mime finds a door, mimes a key, tries a hundred increasingly absurd keys, then the door opens only after the visitor supplies an authorized action. This teaches that a visible affordance is not authorization.
- **Digital reality gag — event-horizon curtain:** the mime crosses a distance/fidelity boundary and is reduced to a silhouette; it waves, leaves a hat behind, and reappears when the observer approaches. This must be tied to Renderer-selected fidelity/visibility evidence, not a hand-authored disappearing trick masquerading as renderer behavior.

## Deterministic authoring and evidence

Use existing Gesture definitions, evaluator, variation profiles, and motion trace sampler. Keep the first catalogue small and testable:
- one immutable definition per procedure;
- stable procedure and transform identities;
- explicit normalized phase boundaries and semantic anchors;
- complete authored transform values at each keyframe where continuity is intended;
- deterministic samples at endpoints and phase boundaries;
- continuity assertions for shared boundaries;
- golden vectors for representative poses;
- optional stable identity variation only where it improves the performance, with narrow bounds so the gag remains readable.

The current evaluator interpolates translation/scale piecewise-linearly and rotation with quaternion spherical interpolation. It does not compose a general 3D rig hierarchy, solve balance, infer contact, or create world-space anchor transforms. A provider/host must resolve the semantic anchors and map the procedure-local channels to a concrete target. The trace sampler yields local requested-pose snapshots and local tracks; it does not turn them into world-space paths.

### Suggested test matrix

| Test | Expected proof |
|---|---|
| Definition validity | Each procedure has ordered normalized keyframes and stable named channels |
| Deterministic replay | Same definition, elapsed time, variation, and identity seed produce equal poses |
| Identity variation | Different stable identity seeds vary only within declared bounds |
| Phase continuity | Adjacent phases agree at authored transition boundaries |
| Trace parity | Each track point equals the corresponding transform in its sampled pose |
| Semantic-anchor coverage | Every required anchor/channel mapping is declared; no silent fallback |
| Negative boundary | Missing/stale/wrong-frame anchor is reported by the consumer, not fabricated by Gestures |
| Outcome honesty | No test labels a requested hand/foot pose as achieved contact or balance |

## Source-backed first implementation\n\nThe first five procedures now exist in `MotionStudioMimeGestureCatalog` on `development`: `mime.wall-resistance`, `mime.elevator-ride`, `mime.invisible-box`, `mime.rope-balance`, and the intentionally absurd `mime.digital-elevator-glitch`. Each pairs an immutable `GestureDefinition` with named normalized `MotionStudioMimePhase` intervals and provider-local semantic anchors. `MotionStudioMimeGestureCatalogTests` exercises deterministic CPU evaluation, phase coverage, anchor-channel availability, and `GestureMotionTraceSampler` pose/track parity.\n\nThe source-backed implementation and focused test command are documented in [Motion Studio Mime Gesture Catalog](MOTION_STUDIO_MIME_GESTURES.md). This closes the initial catalogue slice only: it does not create a canonical StoryBuilder character, resolve a rig, move a platform, solve rope tension/balance, detect collision, or render a 3D scene.\n\n## Ownership and integration map

| Concern | Authority |
|---|---|
| Canonical mime identity, character records, dialogue, scene/beat IDs, route, continuity | StoryBuilder |
| Reusable procedure definitions, deterministic local-pose evaluation, trace evidence | Gestures |
| Anchor resolution, host observations, input capture, coordinate conversion, permissions, lifecycle | Host / Experience |
| Collision, contact, support, forces, balance consequences, achieved physical state | Physics |
| Observer-relative visibility and fidelity selection | Renderer |
| GPU-facing scene manifestation and diegetic displays | Visualize |
| Semantic controls and accessible HUD | GUI / host |
| Cross-destination continuity and transitions | Experiences + host, consuming StoryBuilder canon |

The first Motion Studio mime should be an exemplar, not a new runtime. Other repositories should create their own performer concepts only with their own domain owners and StoryBuilder continuity. Examples for future exploration include a Physics mime defeated by gravity, a Visualize mime negotiating event-horizon fidelity, a City mime trying to erect an unregistered building, a ConstructorBots mime whose crew demands a valid work order, and a Bunnies mime that cannot herd rabbits because rabbit behavior is not theatrical stage direction.

## Visitor experience principles

- The mime communicates silently first; optional audio, captions, and transcripts add detail but are never required.
- Every gag has a visitor-readable cause and, where appropriate, a way to inspect the governing rule.
- The visitor can opt out, pause, reset, or use a reduced-motion presentation.
- Keyboard focus and interaction alternatives remain available; no gag requires pointer lock or fast reflexes.
- Avoid humiliating the visitor. Failed attempts are playful experiments with clear reset.
- Never use flashing, startling audio, or forced camera motion as the punchline.
- Keep the performer legible at the appropriate observer fidelity. Do not let a joke obscure essential controls.

## Delivery boundaries

This design is not a Pages-ready scene. Gestures' immersive Motion Studio gate still requires a real Workshop-owned full-screen 3D host, canonical StoryBuilder records, a genuine scene/frame integration, accessible controls, and exact-source acceptance. The current HTML exhibits remain legacy evidence surfaces. Do not enable a preview manifest merely to show the idea, and do not deploy until the existing gate passes.

The first implementation step is to turn the four starter procedures into a source-backed public catalog and tests using existing Gestures APIs, then attach generated trace evidence. A later integration step can bind the performer to a real rig and scene. The mime circuit expands destination by destination only as each repository can demonstrate its own real domain mechanic.

## Coordination

- Gestures issue: [#53 — Explore the Workshop Mime Circuit and the first Motion Studio performer](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/53).
- Shared canon/route coordination: [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).
- Existing Motion Studio contract: [Immersive Motion Studio](IMMERSIVE_MOTION_STUDIO.md).
- Existing local-pose trace contract: [Gesture Motion Traces](GESTURE_MOTION_TRACES.md).
