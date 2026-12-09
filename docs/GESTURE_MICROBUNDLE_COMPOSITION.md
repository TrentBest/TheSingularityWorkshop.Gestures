# Gesture and Magic MicroBundle Composition Blueprint

> **Status: architecture and packaging plan.** This document defines proposed capability boundaries and a staged integration path. It does not claim that Gestures currently ships executable MicroBundles or that the magic-school Experience is implemented.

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

## First executable vertical slice

The first slice should prove the packaging seam without prematurely implementing a live magic runtime:

1. Confirm the current MicroBundleDomain development contract and the dependency-policy/source-integration gate.
2. Add the smallest supported MicroBundleDomain source/package dependency to the appropriate Gestures integration project—do not duplicate IMicroBundle, descriptor, dependency, or portable-identity contracts inside Gestures.
3. Wrap one Gestures-owned capability (the deterministic spatial affordance evaluator) as an IMicroBundle with a stable provider contract and explicit, pinned dependencies.
4. Compose it with a small in-memory catalog through the supported FSM_COS development contract; do not require Azure or production repository credentials for the first test.
5. Test exact dependency closure, missing dependency, incompatible version, configuration validation, deterministic output, and fail-closed behavior.
6. Only after that seam is proven, add the multi-effector capability and have Experiences author a minimal rune-weaving consumer.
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
- [VR Magic — Gesture Weaving Scenario](MAGIC_SPELLCASTING_SCENARIO.md)
- [Gesture domain map](GESTURES_DOMAIN_MAP.md)
- [Gestures adaptive-affordance implementation track](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/issues/42)
- [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain)
- [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository)
- [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS)
- [Experiences — Elemental Weaving Academy](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/80)
- [MyVR — spatial gesture-guidance adapter](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47)
- [StoryBuilder shared-universe coordination](https://github.com/TrentBest/StoryBuilder/issues/21)
