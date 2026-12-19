# Repository Instructions for AI Agents

## Package-aware release branch semantics — mandatory

The permanent branch target is exactly `master` and `development`. Do not create additional persistent branches. Work on `development` unless the owner explicitly authorizes another branch.

For a repository that produces a NuGet package, branch meaning depends on verified publication history:

- **Never published:** `development` is authoritative. `master` is pre-release scaffolding, not a released-package baseline, and may be identical to `development`. Before the first release, the owner may replace/reset the pre-release `master` tree to the verified, approved `development` candidate. Do not preserve artificial pre-release history as though it represented a NuGet release.
- **Previously published:** `master` represents the exact source commit corresponding to the latest successfully published NuGet package. `development` remains the active forward-moving source. Do not move `master` merely to make it match newer development work.
- **First release transition:** after the exact candidate passes its release gates and the owner explicitly authorizes publication, publish that approved candidate and establish `master` at the exact released source commit. Afterward, development may advance independently.
- **Classification evidence:** verify publication history from the authoritative NuGet feed and release/publish evidence. Do not infer publication from a project file, version string, tag, successful pack job, skipped publish job, or branch name.
- **If this repository does not publish NuGet packages:** do not invent a NuGet baseline. Identify the actual shipped artifact and its authoritative release evidence before assigning release meaning to `master`.

Equality is expected for an unreleased package; divergence is expected after a released package's development branch advances. If publication state cannot be verified, classify it as `unknown` and preserve both refs until clarified.

This policy does not grant blanket permission to publish, force-push, replace a branch, merge, delete branches, or deploy. Obtain explicit owner authorization for each such operation. Never publish NuGet packages without explicit authorization. Branch equality and green CI are evidence, not release authorization.

## Agent operating rules

- Read the repository's existing architecture, task, and implementation documents before changing source.
- Preserve repository-specific architecture and dependency boundaries.
- Verify current branch heads and exact-commit CI evidence; do not rely on remembered state.
- Do not claim a build, test, release, or integration succeeded without current evidence.
- Do not discard useful work merely because a branch is old or divergent. Reconcile it and report exact safe-to-delete candidates; the owner performs deletion.
- Prefer implementation and verifiable results over speculative plans.

## Workshop technology sovereignty — mandatory

- The permitted external platforms for product delivery/orchestration are GitHub and the owner's OpenClaw system/repository. Codecov is an explicitly owner-approved optional exception for test-coverage reporting in repositories already configured for it; it is not a product/runtime dependency and must not be mandated across all repos. OpenClaw is accessed through the owner's repository and approved workflows; this is not permission to add arbitrary hosted agents, SaaS services, telemetry, asset CDNs, or remote execution providers.
- The product/runtime technology stack must be the owner's Workshop technology. Before adding any package, framework, engine, renderer, physics engine, animation system, browser runtime, cloud service, CDN asset, or code generator, identify the owning Workshop repository and its actual contract. If no owned capability exists, stop and report the gap; do not fill it with a third-party substitute.
- Three.js is prohibited. Do not introduce it, recommend it, scaffold it, load it from a CDN, or copy an implementation that depends on it. The same prohibition applies to substituting Unity, Unreal, Godot, Babylon.js, PlayCanvas, or another external engine/renderer for the Workshop stack.
- Browser delivery is a host/platform target, not permission to import a third-party scene engine. Use the owned path: StoryBuilder for experience narrative/route; FSM_API and FSM_UserIO for behavior/semantic interaction; Physics for physical truth; Renderer for observer-relative representation; Visualize for manifestation/execution; the appropriate owned host (including ServerApp / AnyApp where applicable) for device and lifecycle integration. Gestures owns procedure data/evaluation only within its documented boundary.
- GitHub Actions, GitHub Pages, GitHub Packages, and repository-hosted source/evidence are allowed GitHub surfaces. OpenClaw is allowed only as the owner's declared agent/orchestration surface. Do not silently introduce another CI, hosting, package, analytics, identity, storage, or agent service. Preserve existing approved Codecov coverage integration where configured.
- .NET 10 and its standard language/runtime toolchain are the current implementation baseline. Test/build tooling may be used only as development verification dependencies; it must not become an unapproved product/runtime architecture dependency. Record every direct runtime package and its owning purpose in the dependency inventory.
- If an existing file, workflow, demo, or dependency violates this policy, document the exact location and status. Do not hide it, quietly normalize it, or describe it as approved. Replace it only with a verified Workshop-owned path; do not remove working evidence before a replacement is proven.
- Treat this policy as a cross-repository constraint. When coordinating with another repository, link this policy and explicitly state that no third-party renderer/engine may be introduced as a convenience.

## Documentation alignment — mandatory

- Follow the shared [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md) and the repository's [Documentation Index](docs/DOCUMENTATION_INDEX.md).
- Keep the README as the reader's front door; maintain domain-specific theory, architecture, exact contracts, runnable examples, source/type maps, UML/use-case coverage, Gallery, and evidence/status documents as applicable.
- Every implementation claim must map to current source and tests. Distinguish implemented, research prototype, conceptual proposal, planned, and not applicable. Name the commit/scope for evidence; do not imply a fixture proves production integration.
- Update the implementation/documentation matrix and index whenever source, public contracts, tests, or major domain capabilities change. Keep one authoritative home per fact and link to it elsewhere.
- Preserve the repo's own theory. FSM_COS supplies editorial/structural standards, not Gestures domain theory. Link to neighboring owners rather than copying their theory or claiming their responsibilities.
- Keep changes on development; exactly development and master are permitted. Never alter master, publish NuGet, merge/release, or deploy Pages without the owner's explicit authorization.
