# Gesture and Magic MicroBundle Composition Blueprint

> **Status: two executable adapters and the FSM_COS composition acceptance test are implemented and passed exact-head CI.** [Build/test/package workflow #49194030099](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/49194030099) passed on `4d2de9ede9231c3dff2ae2d13dc5a7dc712db611`. The solution test step includes this separate integration project against published FSM_COS 0.1.0-alpha.6, and the workflow separately compiles the adapter against pinned MicroBundleDomain development source. This does not verify portable ontology composition or publish a Gestures package. The adapters wrap deterministic procedure evaluation and spatial-affordance acceptance through the published MicroBundleDomain 1.0.1 runtime contract. They are not published Gestures packages or portable ontology artifacts, and the magic-school Experience is not implemented.

## The design rule

A MicroBundle is one coherent capability that can be independently identified, versioned, configured, loaded, and composed. It is not a synonym for a DLL, class, file, spell, or visual effect.

The goal is to let a creator build a new magic system by selecting and replacing capabilities—not by inheriting an academy-specific monolith. A fantasy RPG might reuse spatial targets and two-effector weaving with a completely different rune grammar. A sci-fi game might reuse the same affordance and timing capabilities for a telekinetic interface. A tabletop companion might reuse the spell grammar and progression records without a VR host.

The Workshop's existing boundaries remain authoritative:

| Question | Owner |
|---|---|
| What is a capability and how does it participate in composition? | [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) |
| Where are immutable capability artifacts stored and retrieved? | [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) |
| How are dependency closures resolved and composed? | [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) |
| What physical procedure and guidance semantics are reusable? | Gestures |
| What spells, rune grammar, progression, and strain rules mean? | Experiences / the owning magic domain |
| What device observations and avatar mapping are available? | MyVR |
| What contact and physical outcomes occurred? | Physics |
| How are runes, ghosts, threads, and spheres represented? | Renderer / Visualize / host presentation |
| What school, people, lessons, and events exist in canon? | StoryBuilder |

## Proposed capability catalogue

Names below are **illustrative ontology candidates**, not registered or published identities. Final canonical ontology strings, IDs, versions, and dependency pins must be reconciled with MicroBundleDomain and the Workshop ontology authority before publication.

### Gestures-owned capabilities

| Capability boundary | Responsibility | Dependency direction |
|---|---|---|
| Gesture procedure evaluation | Definitions, anchors, keyframe evaluation, deterministic pose output | Foundation |
| Spatial affordance evaluation | Target geometry, acceptance envelopes, phase/timing evaluation, expiry and deterministic traces | Procedure evaluation |
| Multi-effector coordination | Two-or-more effector requirements, synchronization windows, handoff and interruption semantics | Spatial affordance evaluation |
| Procedure repertoire | Reusable learned action catalog and stable references to procedures | Procedure evaluation; optional guidance capability |
| Presentation-neutral guidance state | Readiness/progress/expiry facts suitable for renderer/host projection | Spatial affordance evaluation |

These are capability boundaries, not an instruction to split every source file into a separate artifact. If two pieces cannot be independently versioned, configured, or reused, keep them together.

### Magic-domain capabilities

These belong to Experiences or a future separately owned Magic domain—not to the Gestures library:

| Capability boundary | Responsibility | Reuse opportunity |
|---|---|---|
| Element identity catalogue | Element IDs, metadata, compatibility tags, Spirit alignment metadata | Any world that uses elemental identities |
| Rune layout and permutation | Casting-plane geometry, five-slot layout policy, deterministic permutation | Any spatial symbolic interface |
| Weave grammar | Required/optional elements, simultaneous connections, ordering, switching, completion rules | Alternative spell systems and crafting |
| Thread/charge model | Accepted channel amount, growth/hold semantics, modifiers and constraints | Enchanting, alchemy, power routing |
| Strain and recovery policy | Accumulation, warning bands, overload, recovery and consequences | Any system with channeling cost |
| Spell/action catalogue | Versioned spell definitions referencing grammar and procedure capabilities | Game-specific or creator-authored spellbooks |
| Lesson/progression content | Unlocks, curriculum, teaching sequences, assessment | Academy Experience and other learning worlds |

Do not make one artifact per rune merely to look modular. Start with one independently versioned element catalogue that exposes stable element identities; split an element or provider into its own MicroBundle only when independent authorship, distribution, versioning, or optional availability justifies it.

### Host and presentation capabilities

- **MyVR** can publish device/session adapters and avatar-effector mapping as host-owned capabilities. It must not redefine Gesture semantics or Experience spell rules.
- **Physics** can publish optional contact, reachability, constraint, and projectile-result providers. A magic system without physical collision should not be forced to depend on them.
- **Renderer / Visualize** can publish optional rune, ghost, thread, particle, and sphere presentation providers. Presentation never becomes authoritative spell state.
- **StoryBuilder** supplies canonical references and narrative records; canon is not embedded in reusable runtime bundles.

## Example dependency graph

The following is a conceptual graph, not a committed manifest:

~~~text
Gesture Procedure Evaluation
          |
          v
Spatial Affordance Evaluation
          |
          v
Multi-Effector Coordination
          |
          +-----------------------------+
                                        |
Element Identity Catalogue             |
          |                             |
          v                             |
Rune Layout / Permutation               |
          |                             |
          v                             |
Weave Grammar --------------------------+
          |
          +------> Thread / Charge Model
          |                  |
          |                  v
          +------> Strain / Recovery Policy
          |
          v
Spell / Action Catalogue
          |
          v
Elemental Weaving Academy Experience

Optional host/presentation providers:
MyVR observations + avatar mapping
Physics contact/reachability
Renderer / Visualize projections
~~~

A consumer that only needs generic spatial guidance should not pull in magic. A consumer that wants a magic system can request the spell capabilities and their transitive dependencies. A non-VR host can replace MyVR with its own observation adapter. A non-rendered simulation can omit presentation providers.

## Portable identity, versioning, and dependency rules

1. Each published capability receives a canonical ontology identity and exact semantic version under the authoritative ontology process.
2. Published revisions are immutable. A changed contract or behavior receives a new version; breaking changes follow the ecosystem's version policy.
3. Portable references pin ontology + exact version and, where publication/runtime policy requires byte pinning, SHA-256.
4. Dependency declarations are explicit, exact-version pins. No dependency is discovered by hard-coded bundle IDs, reflection scans, or host-specific magic branches.
5. Repository-local storage handles, platform-local runtime slots, and MicroBundleDomain numeric runtime IDs are distinct. Never put a repository storage handle into an Experience manifest.
6. Configuration is separate from artifact identity and is validated by the capability that owns its schema.
7. Optional providers are truly optional: missing renderer, audio, haptics, or Physics integrations must not invalidate a portable spell definition unless that capability is explicitly required.
8. No artifact may claim a host capability merely because a matching interface name exists. Provider contract identity and exact contract version must be declared and resolved by the host.

## Current executable evidence

Two adapters now exist in `src/TheSingularityWorkshop.Gestures.MicroBundles`:

- `GestureProcedureEvaluationMicroBundle` implements the published `IMicroBundle` contract from `TheSingularityWorkshop.MicroBundleDomain` **1.0.1** and delegates directly to the deterministic `GestureEvaluator`.
- `SpatialAffordanceEvaluationMicroBundle` exposes the new deterministic sphere/box target evaluator with effector/frame matching, tracking confidence/state, monotonic freshness, availability/expiry, and tolerance.
- The host supplies the non-zero in-process `MicroBundleDescriptor.Id` and exact version. That numeric ID is a local runtime identity only—not a portable ontology identity, repository storage handle, or serialized Experience manifest value.
- The adapter is stateless, declares no MicroBundle dependencies, performs no load-time registration, and reports no arbitration changes.
- The core test suite checks the neutral interface/descriptor boundary and exact output parity with the core evaluator.
- A separate host-owned integration test project references FSM_COS 0.1.0-alpha.6 and composes **both** adapters as independent roots through an in-memory `IMicroBundleCatalog` and numeric `RuntimeManifest`; it asserts that the returned `RuntimeAssembly` contains both original evaluable capabilities and exercises the spatial evaluator.

The published 1.0.1 package targets .NET 8 and is consumable by this .NET 10 solution. The integration project defaults to that exact package and also exposes an explicit `WorkshopUseRepositorySources=true` opt-in that references the sibling MicroBundleDomain development project, with a fail-fast path check. Gestures CI now checks out MicroBundleDomain at immutable source revision `45a355251591ad2c679cbaa019e3ad5e322f7409` and builds the adapter in source mode through an explicit project-path override. This mirrors the source-mode gate already used by FSM_COS; it does not silently switch dependency surfaces or claim the portable/typed-provider path is implemented. MicroBundleDomain's current development source targets .NET 10 and adds typed, versioned provider preparation and portable identity contracts that are **not** in published 1.0.1. The adapter intentionally uses only the shared base runtime contract until those additive source contracts are needed and their source revision is pinned in the consuming build.

**What this proves once exact-head CI passes:** Gestures can expose an existing deterministic capability through the neutral published MicroBundle runtime interface, and a separate consumer/test project can compose it through the published FSM_COS numeric compatibility path. The Gestures runtime project itself does not take a dependency on FSM_COS, MicroBundleRepository, MyVR, or presentation systems.

**What it does not prove:** the portable ontology-string manifest path, immutable artifact retrieval/digest verification, source-only typed-provider resolution, or third-party package distribution. The FSM_COS proof uses its published numeric compatibility path, not the source-only portable projection gate. The adapter project is an in-repository integration surface and is not packed for publication. Exact-head CI is the acceptance gate for this newly added composition test. The procedure-evaluation and spatial-affordance adapters are now implemented. Multi-effector synchronization, presentation-neutral guidance lifecycle, and any bundle dependency graph beyond independent roots still need their own contracts and test-backed implementations.

## Next executable vertical slice

The first slice should prove the packaging seam without prematurely implementing a live magic runtime:

1. Verify the two-root in-memory FSM_COS composition test and the spatial evaluator boundary suite against the exact development head; extend composition coverage to dependency closure/failure only after the baseline is green.
2. Add multi-effector synchronization and phase/interruption semantics as a separate Gestures capability, then expose it through its own MicroBundle adapter.
3. Add a source-mode composition acceptance path using the approved sibling-source gate only when the cross-repository dependency-policy gate explicitly permits the exact source revisions. Keep FSM_COS out of the Gestures runtime project and do not require Azure or production repository credentials.
4. Reconcile source-only portable identity/provider contracts only when that gate is satisfied. Do not duplicate those contracts or infer that published MicroBundleDomain 1.0.1 contains them.
4. Implement and test a distinct spatial affordance capability in Gestures, then wrap it as a separate MicroBundle only when it has a stable reusable contract.
5. Add multi-effector coordination as another capability only when it can be independently versioned and reused.
6. Coordinate with Experiences to consume procedure/guidance capabilities while retaining Experience ownership of rune/weave/strain rules.
7. Package/store immutable artifacts through MicroBundleRepository only after portable identity, digest, and materialization policy are verified end-to-end.

The currently published MicroBundleDomain package and its development source do not necessarily target the same framework/API surface. Do not add an assumed package version or silently bind to a development-only interface. Prefer the approved sibling-source integration path for development, and record the exact package/source revision used by CI.

## Evidence and honest status

- Gestures currently contains a deterministic CPU procedure evaluator and research/test fixtures. This blueprint does not convert those into live device tracking, IK, ghost rendering, or spell execution.
- The existing magic test fixture is a consumer-owned acceptance example; it is not a reusable MicroBundle or production spell engine.
- MicroBundleDomain owns the neutral MicroBundle contract. Gestures must consume it rather than fork it.
- MicroBundleRepository owns artifact delivery; FSM_COS owns composition. Gestures must not implement either.
- StoryBuilder owns the school narrative and canonical lesson/character records. The Motion Studio / academy Pages story remains coordinated, not canonically published by this document.

## Related work

- [Adaptive Gesture Guidance](ADAPTIVE_GESTURE_GUIDANCE.md)
- [Spatial Affordance Evaluation](SPATIAL_AFFORDANCE_EVALUATION.md)
- [VR Magic — Gesture Weaving Scenario](MAGIC_SPELLCASTING_SCENARIO.md)
- [Gesture domain map](GESTURES_DOMAIN_MAP.md)
- [Gestures adaptive-affordance implementation track](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/42)
- [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain)
- [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository)
- [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- [Experiences — Elemental Weaving Academy](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/80)
- [MyVR — spatial gesture-guidance adapter](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47)
- [StoryBuilder shared-universe coordination](https://github.com/TrentBest/StoryBuilder/issues/21)

## Living evidence experience

The Pages source includes the [Spatial Acceptance Lab](spatial-affordance-lab.html). Its `tools/spatial-affordance-demo` generator executes the actual C# evaluator against a deterministic synthetic case set and writes `docs/assets/spatial-affordance-trace.json` with the source revision. The build workflow uploads that generated trace with the Pages assets. The browser only visualizes captured evaluator outcomes; it does not reimplement acceptance logic and does not consume live controller or user-pose data.

The lab is an engineering exhibit, not a canonical academy scene. StoryBuilder owns the shared visitor route, characters, and scene continuity; Gestures owns the evaluator semantics and evidence provenance.
