# Physics motion handoff

**Status:** proposed integration boundary. This is not a new runtime API and does not claim that Gestures currently owns authoritative world motion or collision.

## 1. What Gestures currently provides

A Gesture is a reusable description of a procedure. The current reference evaluator evaluates named local transforms from normalized keyframes, interpolating translation and scale and using quaternion spherical interpolation for rotation. The output is an evaluated local pose.

That output is useful motion intent, but it is not by itself:

- a world-space trajectory for an identified physical body;
- a guarantee that the target can reach the requested pose;
- an applied force or torque;
- a collision/contact result;
- authoritative movement or a committed physical state.

The current evaluator's pose interpolation must not be described as a general (f(t)) physics solver. The spring-damper equation and motion-contribution catalogue remain exploratory research, not a frozen runtime contract.

## 2. Inspectable per-transform traces

`GestureMotionTraceSampler` is now an implemented inspection layer over the CPU reference evaluator. It emits the ordered solid pose samples and a separate time series for each named transform. This gives a consumer a precise source for drawing each point's path through space after the consumer has applied its own rig mapping and coordinate-frame composition.

The trace is still local requested pose data. Gestures now also provides a separate, implemented kinematic mapping path: `GestureRigPoseEvaluator` maps evaluated transform tracks through caller-supplied `GestureRigPartBinding` entries into a `ResolvedArticulatedRigPose`, and `GestureRigAnchorResolver` maps declared semantic anchors through explicit `GestureRigAnchorBinding` entries into an immutable `ResolvedGestureAnchorSet`. The evaluated-pose anchor overload verifies and retains both Gesture and rig identity. The root projection offset remains separate from the rig-to-world transform; the host decides whether and how that presentation-level offset participates in its projection.

These resolved world transforms are still kinematic pose data, not a world-space physical-body trajectory with declared geometry and motion bounds. They are not a force/impulse, collision sweep, contact result, or achieved state. The renderer may ghost resolved pose snapshots and draw individual transform trails, but Physics must consume an explicitly mapped request with declared units, frames, target identity, geometry, and motion semantics.

## 3. Evaluator time semantics that the adapter must preserve

The current `GestureEvaluator.EvaluateWithSample` accepts elapsed seconds and a positive duration, but its interpolation domain is normalized progress, not world time.

- Deterministic speed variation scales elapsed time before division by duration.
- Negative elapsed time is clamped to the start; progress is clamped to [0, 1].
- Keyframe times are normalized progress values.
- Translation and scale are interpolated between neighboring local transforms; rotation uses the pose interpolation contract.
- The evaluator returns named local transforms and a lateral offset. It does not identify a physical body, compose a world transform, or report achieved motion.
- Variation samples are caller-supplied and validated; the host owns their stable identity/keying policy.

Therefore a host experiment must pin the exact definition/version, duration, variation sample, target mapping, frame/unit conversion, and logical-time-to-elapsed-time mapping. Re-evaluating the same elapsed time with different speed variation is not the same trajectory. A fixed elapsed-time sample sequence is deterministic only when those inputs are fixed.

The evaluator's current interpolation is piecewise over normalized keyframe intervals. The one-sided finite-difference slopes can differ at a keyframe; the new regression test verifies that distinction for a fixture. It does not add derivative outputs. A host adapter may estimate segment slopes for a declared linear-translation fixture, but must mark the keyframe boundary as derivative-discontinuous rather than expose an invented acceleration there.

## 4. Proposed adapter boundary

Keep Gestures and Physics independently usable. A host-side adapter should map a versioned Gesture definition and target mapping into an explicit motion request for Physics. The Physics core must not reference Gestures types.

The adapter contract should identify:

- Gesture definition ID/version and deterministic variation inputs;
- target body identity and transform mapping (the current Gestures-side track-to-part and semantic-anchor-to-part mappings are explicit kinematic inputs, not Physics body/geometry mappings);
- logical time origin, duration, and progress/evaluation policy;
- coordinate frame and units;
- whether the result is a prescribed kinematic path, a controller target, or a typed physical contribution;
- pose and any derivatives only when their semantics are defined;
- continuity/validity boundaries and conservative motion bounds;
- the policy for unsupported targets, missing transforms, interruption, and invalid evaluation.

A target path and a force contribution are not interchangeable. A prescribed actuator path can move a mechanism kinematically while Physics accounts for contact reactions where supported. A controller target can be resisted or displaced by Physics. A force/torque contribution must instead declare units, frame, application point, activation, and validity.

## 5. Derivatives and time evaluation

The adapter must not promise derivatives that the source evaluator does not provide.

- Piecewise-linear translation has a defined segment velocity but a velocity discontinuity at a keyframe where segment slopes differ.
- Classical acceleration is not defined at such a discontinuity; report the boundary or use a documented bounded approximation.
- Quaternion interpolation needs an explicit angular-velocity convention before angular derivatives can be exposed.
- A stateful spring-damper response requires state initialization, integration method, timestep, and evaluation order. It cannot be treated as a pure arbitrary-time function without a separate reconstruction/closed-form strategy.

Physics uses these declarations to choose a safe prediction interval and conservative swept-volume bounds. If the path cannot be bounded safely, the adapter must expose that limitation rather than manufacture certainty.

## 6. Physical authority and observations

Physics owns the achieved physical state and confirms interactions. Gestures may supply intent and stable semantic anchors, but it does not decide whether contact occurred, whether a joint broke, whether a structure deformed, or whether a body completed its task.

The interaction result should return through stable body/feature identities and versioned observations. Gestures or the host may then use those observations to interrupt, adapt, or select a subsequent procedure. Visualize presents the physical evidence; it does not replace it.

## 6. Existing offline motion research

The repository already contains a dependency-free Python [motion-lab harness](../tools/motion-lab/README.md). It compares linear/eased kinematic baselines with a one-dimensional, fixed-step spring-damper tracker and records stable per-identity parameter samples as CSV. Its tests establish deterministic sampling and repeatability for that scalar experiment.

That harness is useful evidence for the motion-law research, but it does **not** provide a world-space (f(t)) contract in the .NET evaluator, finite-body trajectory bounds, angular derivatives, or collision prediction. Do not duplicate its scalar spring-damper experiment as if it solved the motion-to-contact problem. The next experiment is a separate geometric/trajectory study, with the existing harness retained as the scalar response reference.

## 7. Current reciprocal Physics implementation (development)

A read-only review of Physics `development` at commit `c5390b37c723a983fe1143a71ebd8d4c048af587` found more integration work than this handoff previously recorded:

- Physics implements `PrescribedKinematicMotionDefinition` and a pure absolute-logical-time evaluator with `ConstantVelocity` and `QuinticSmoothStep` profiles. Its documented contract uses metres, seconds, radians, a right-handed world frame, stable actor/definition identity, and explicit speed/acceleration ceilings. A separately supplied achieved `RigidBodyState` is required for commit/arrival validation.
- Physics contains `tests/GesturesIntegration/PhysicsContactObservationAdapter.cs` and focused tests. This test-only adapter maps a valid Physics `ContactObservation` into Gestures' `ContactObservation`, preserving contact identity and representable normal force. Missing measurements remain unavailable; impulse is not converted into force; load outcome remains `NotEvaluated`; inactive contact maps to `NoContact` without inventing release history. The integration test project references both packages, while the Physics core remains independent of Gestures.
- Physics' `ContactObservation` documents world-frame metres for contact point, a unit A-to-B normal, metres/second for relative velocity, newtons for optional normal force, newton-seconds for optional impulse, and explicit logical step/time.
- Physics' `docs/ARTICULATED_MECHANICS_CONTRACT.md` still marks general articulated rigid-body solving, constraint reaction loads, structural failure, and topology changes as proposed/future work. Its current observation primitives must not be mistaken for those capabilities.
- Physics' `docs/MOTION_DRIVEN_INTERACTION_PIPELINE.md` explicitly limits the prescribed-motion evaluator: it is not a general Gestures adapter, collision/contact solver, articulated limb dynamics, gait, balance, obstacle response, or environmental resistance. The Experiences host-composition sample is synthetic and no-contact.

This is real reciprocal contract/test evidence, but not yet a full Gesture-to-Physics motion integration. The existing adapter translates Physics observations back into Gestures feedback; it does not convert `ResolvedArticulatedRigPose` or `ResolvedGestureAnchorSet` into Physics body geometry, prescribed-motion definitions, or achieved state. The prescribed-motion API currently describes one rigid actor trajectory, not a multi-part articulated rig. No shared rig-to-body/shape mapping or production world-host transaction has been established.

## 8. Next integration experiment

Build on the already implemented Physics trajectory and contact-observation contracts rather than re-implementing them:

1. Select one existing deterministic Gesture with a single translation track and an explicit caller-owned rig-part mapping. Pin its definition, variation sample, rig identity, and evaluation schedule.
2. In a host-side/test-only adapter, map that track to one stable Physics actor identity and a declared world-frame pose. Document the transform composition and units; do not infer a Physics shape from a semantic anchor.
3. Construct a Physics `PrescribedKinematicMotionDefinition` only for a path that can be represented by its supported constant-velocity or quintic profile. If the Gesture's piecewise keyframes cannot be represented without changing semantics, report the mismatch instead of silently approximating it.
4. Supply achieved `RigidBodyState` separately and validate the requested-versus-achieved distinction with Physics' existing commit validator.
5. Use an existing Physics contact-producing model to obtain an observation, then exercise the existing test-only Physics-to-Gestures adapter. Keep contact detection, support conclusions, and physical state ownership in Physics.
6. Record the exact unsupported boundary: multi-part rig topology, per-part physical geometry, joint constraints/reaction loads, and articulated dynamics remain out of scope until Physics supplies those contracts.

The acceptance result should be a narrow host/test composition proving identity, frame/time mapping, requested-versus-achieved separation, and observation round-trip. It must not claim a production articulated-body simulation or freeze a cross-package public adapter prematurely.

## 9. Historical geometric/trajectory research

Before adding a public API:

1. Choose one simple translation path with a stable target identity.
2. Define its logical time mapping and motion mode.
3. Evaluate position at deterministic sample times and compare it with an analytic reference.
4. Declare the velocity discontinuity at a piecewise-linear keyframe.
5. Map the finite body shape through the path and calculate conservative swept bounds.
6. Compare predicted sphere contact with the existing Physics constant-velocity swept-sphere baseline.
7. Add a second case with constant acceleration and a third with a curved path; record when the source motion contract cannot provide sufficient bounds.
8. Keep detection observational and do not mutate authoritative body state.

The experiment should report position/time error, derivative validity, broadphase candidates, confirmed contacts, prediction subdivisions, and determinism. Only after this evidence should the packages freeze a shared adapter contract.

---

*The Singularity Workshop — edify, not mystify.*

![The Singularity Workshop](https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png)


Before adding a public API:

1. Choose one simple translation path with a stable target identity.
2. Define its logical time mapping and motion mode.
3. Evaluate position at deterministic sample times and compare it with an analytic reference.
4. Declare the velocity discontinuity at a piecewise-linear keyframe.
5. Map the finite body shape through the path and calculate conservative swept bounds.
6. Compare predicted sphere contact with the existing Physics constant-velocity swept-sphere baseline.
7. Add a second case with constant acceleration and a third with a curved path; record when the source motion contract cannot provide sufficient bounds.
8. Keep detection observational and do not mutate authoritative body state.

The experiment should report position/time error, derivative validity, broadphase candidates, confirmed contacts, prediction subdivisions, and determinism. Only after this evidence should the packages freeze a shared adapter contract.

---

*The Singularity Workshop — edify, not mystify.*

![The Singularity Workshop](https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png)
