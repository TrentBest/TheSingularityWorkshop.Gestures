# Workshop technology sovereignty

## 01 — What this policy governs

This repository is part of The Singularity Workshop. Its product architecture is built from Workshop-owned technology. GitHub and the owner's OpenClaw system are the permitted external platforms for product delivery and orchestration. **Codecov is an explicitly approved optional exception for test-coverage reporting** where a repository already uses it; it is not a product/runtime dependency and must not be forced across every repository. This is a repository-level implementation constraint, not a preference about visual style.

**Three.js is not an approved dependency.** No source, workflow, Pages exhibit, tutorial, generated artifact, or downstream integration may add Three.js directly, load it from a CDN, or require another repository to install it.

## 02 — Why the boundary exists

A third-party engine or hosted service introduced as a shortcut becomes an architectural dependency: it dictates runtime, data model, rendering, deployment, debugging, licensing, and future integration choices. That fragments the Workshop stack and teaches downstream repositories the wrong dependency direction.

A browser is a delivery environment. It does not imply a third-party browser engine. A 3D experience must be implemented through the Workshop's own contracts and execution path.

## 03 — Approved technology ownership

Use the owning Workshop repository and its actual, source-verified contracts:

| Concern | Owner / boundary | Do not substitute |
|---|---|---|
| Experience identity, narrative, scene/beat sequence, visitor route | StoryBuilder | External website/experience framework |
| Finite-state behavior and lifecycle primitives | FSM_API; FSM_Execution where its workflow contract applies | Handwritten replacement state machine or third-party workflow engine |
| Semantic user intent and interaction contracts | FSM_UserIO | Raw device/browser events as domain meaning |
| Physical truth, collision, forces, achieved outcomes | Physics | Third-party physics engine |
| Observer-relative representation, fidelity, event horizons | Renderer | Three.js or another rendering engine |
| Visualization manifestation and execution | Visualize | Three.js, Babylon.js, WebGL helper engine, or third-party scene renderer |
| Host, device, process, desktop/GPU integration | Owned host projects such as ServerApp and AnyApp, according to their contracts | External hosted runtime or device framework |
| Reusable physical procedure and deterministic pose evaluation | Gestures | Engine-specific animation framework |

This table states ownership boundaries, not a claim that every integration is complete. Verify the actual API and implementation before consuming a capability. If an owned path is missing, create or coordinate the missing Workshop contract; do not bridge the gap with an outside product.

## 04 — Permitted external surfaces and dependency rules

**Permitted external platforms/services:**
- GitHub: source control, issues, pull requests, Actions, Packages, Pages, and repository-hosted evidence.
- OpenClaw: the owner's OpenClaw repository/system and explicitly configured orchestration.

No other external SaaS, hosted agent, CDN, telemetry, analytics, identity, storage, CI, hosting, package registry, asset service, or remote execution service may be added without explicit owner authorization.

.NET 10 and its standard language/runtime toolchain are the current implementation baseline. Development-only build/test tooling is distinct from product architecture, but every direct runtime package must have a documented purpose and owner-approved provenance. A package being available on NuGet does not make it an approved product dependency.

The Workshop may use its own source, packages, renderers, physics, visualizers, hosts, and tools. A dependency on another Workshop repository must follow that repository's published contract and version/source policy; do not reach into private implementation details or invent an adapter.

## 05 — How to evaluate a proposed dependency

Before adding a dependency or recommending it to a consumer repository:

1. Name the capability required and the exact product/runtime path that needs it.
2. Identify the Workshop repository that owns that capability.
3. Inspect its current development source, public contracts, documentation, tests, and integration evidence.
4. If the owned capability is missing, record the gap and coordinate its implementation with the owning repository.
5. If a dependency is still proposed, classify it as runtime, build/test-only, documentation-only, or external service; record its purpose, transitive impact, license, and lifecycle.
6. Stop for owner approval if it is outside GitHub/OpenClaw or would introduce a third-party runtime/engine/renderer.

Do not add a dependency merely because it makes a demo easier, has a familiar API, or can render a quick proof.

## 06 — Verification and existing exceptions

Search source, project files, lock files, HTML, JavaScript, workflows, documentation, and generated artifacts for:
- three, three.js, @react-three, babylon, playcanvas, unity, unreal, godot;
- remote script/style/module URLs and CDN references;
- external service endpoints, telemetry, hosted agent or asset dependencies.

A text search is an audit lead, not by itself proof of runtime dependency. Classify each finding as active runtime, build/test-only, historical documentation, prohibited residue, or false positive. Record the exact path and evidence. Remove or replace prohibited runtime use only after the owned replacement is verified; never conceal a current gap.

A Pages artifact is not approved merely because it builds. It must use the owned technology path, pass the repository's experience/accessibility/interaction acceptance gates, and receive the owner's explicit deployment authorization.

## 07 — Evidence and enforcement

- CI should fail when prohibited third-party engine dependencies are introduced into product/runtime paths.
- Dependency inventory and this policy must remain aligned with project files and workflows.
- Downstream consumer instructions must link here and must not recommend third-party renderer scaffolding.
- A green build proves only the checks that actually ran. It does not prove browser runtime, GPU, device, population-scale, or deployment behavior unless those were explicitly exercised.

**Non-negotiable:** GitHub + the owner's OpenClaw are the only external platforms. The technology that makes the Workshop work is the Workshop's own.

## Current repository audit notes

- The Gestures build workflow retains Cobertura coverage as a GitHub Actions artifact and may also upload it to the owner's approved Codecov project. Codecov is optional reporting, not a product dependency.
- The core Gestures project targets .NET 10 and has no direct package references. The MicroBundles adapter references the Workshop-owned MicroBundleDomain package (1.0.1) and supports an explicit repository-source build path.
- The current documentation SVGs are native SVG assets; their provenance labels distinguish native SVG from actual GUI.SVG usage. SVG markup is not a third-party rendering engine.
- The Pages experience contract explicitly requires the Workshop Visualize/Renderer path and prohibits creating a second rendering framework. The current conventional HTML/2D exhibits are documented as legacy evidence surfaces, not the final experience.
- The repository-wide code-search endpoint returned an incomplete index, so absence of a search hit is not treated as a complete Three.js/CDN audit. The new CI scan checks executable/configuration file types on every build; continue reviewing findings and the actual browser artifact before publication.
