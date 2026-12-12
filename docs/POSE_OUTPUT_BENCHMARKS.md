# Pose output representation benchmark

## Decision

Keep the production `EvaluatedPose.LocalTransforms` representation unchanged. The compact array-backed prototype reduced construction allocation, but its lookup and combined construction-plus-lookup costs were worse on every tested transform count. The sorted-array/binary-search variant was slower still. Neither prototype is justified as a runtime replacement by this evidence.

The allocation reduction does not compensate for the slower lookup in the measured combined workload. The dictionary remains the production representation.

## Runtime performance policy

The priority is to front-load preparation. Build definitions, indexes, lookup structures, buffers, and other reusable state before execution begins wherever practical.

Once execution starts, optimize the hot path for throughput and latency. Do not trade away execution speed merely to reduce allocation counts or bytes. Allocation reduction is valuable when it is free or improves runtime performance; it is not a reason to introduce slower lookups, extra indirection, or more work per evaluation.

This distinction matters when evaluating benchmark results:

- **Preparation cost:** construction and allocation before the simulation or procedure begins.
- **Execution cost:** repeated work performed while agents are moving and procedures are being evaluated.
- **Steady-state lookup:** the cost of accessing already-prepared data during execution.

A lower allocation number is not, by itself, evidence of a faster runtime.

## Evidence

Source commit: [`b22435544de252d3eebb2dd8bc9986c044b3b4c0`](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/commit/b22435544de252d3eebb2dd8bc9986c044b3b4c0)

Workflow: [Measure Gestures benchmarks](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/47478238512)

The workflow built the source and benchmark harness, ran correctness tests, executed the pose-output-representation profile, and uploaded the raw BenchmarkDotNet report plus machine/runtime provenance.

Environment: Ubuntu 24.04.5, AMD EPYC 7763 runner (one CPU allocation, two physical / four logical cores), .NET SDK 10.0.404, .NET 10.0.15, BenchmarkDotNet 0.14.0, Release configuration. These are CI-runner measurements, not desktop guarantees.

### Steady-state lookup

| Transform count | Dictionary | Linear array | Sorted array | Linear / dictionary | Sorted / dictionary |
|---:|---:|---:|---:|---:|---:|
| 6 | 89.50 ns | 171.15 ns | 111.92 ns | 1.91x | 1.25x |
| 12 | 174.84 ns | 402.48 ns | 243.49 ns | 2.30x | 1.39x |
| 24 | 375.08 ns | 1,020.27 ns | 602.27 ns | 2.72x | 1.61x |

### Construction allocation

| Transform count | Dictionary + read-only wrapper | Array-backed | Bytes reduced |
|---:|---:|---:|---:|
| 6 | 592 B | 344 B | 41.9% |
| 12 | 1,192 B | 632 B | 47.0% |
| 24 | 1,912 B | 1,208 B | 36.8% |

The sorted variant allocates the same number of bytes as the linear array variant, but adds sorting cost. Its construction means were 175.14 ns, 582.04 ns, and 2,116.19 ns for 6, 12, and 24 transforms respectively, versus 115.25 ns, 185.32 ns, and 350.72 ns for the dictionary baseline.

### Combined construction and lookup

| Transform count | Dictionary | Linear array | Sorted array |
|---:|---:|---:|---:|
| 6 | 240.02 ns | 259.57 ns | 275.52 ns |
| 12 | 399.79 ns | 604.10 ns | 834.28 ns |
| 24 | 786.36 ns | 1,376.95 ns | 2,765.78 ns |

## Next experiment

Investigate a prepared evaluation path that front-loads reusable structure while preserving fast dictionary lookup semantics. Candidate design: compile the gesture's transform-name union and keyframe-segment metadata once, then evaluate into caller-owned, preallocated per-agent storage. Keep the existing immutable `EvaluatedPose` API as the reference and compatibility path.

This is a hypothesis, not an accepted optimization. Benchmark preparation separately from repeated execution, and compare end-to-end hot-path time at representative rig sizes and population counts. Reject any design that reduces allocation but slows execution. Preserve deterministic samples, interpolation semantics, and the existing immutable snapshot contract of `EvaluatedPose`.

## Prepared-evaluation experiment (benchmark only)

A benchmark-only prototype now compiles each adjacent keyframe pair into a transform union during global setup. During timed evaluation it selects the segment, interpolates the precompiled transform pairs, and writes into a caller-owned dictionary preallocated once per agent. The existing immutable evaluator remains the baseline.

Run the `prepared-evaluation` profile in the **Measure Gestures benchmarks** workflow. The matrix covers 6, 12, and 24 transforms; 2, 4, and 8 keyframes; and cohorts of 1,000 and 10,000 agents. BenchmarkDotNet reports execution time and managed allocation separately.

This experiment deliberately does not change production code or the public API. It tests whether moving keyframe-union construction and transform-name dictionary lookups out of the repeated evaluation path improves execution time after per-agent output maps have been allocated. The prototype preserves the current left-then-right transform union semantics, including holding a transform constant when it exists on only one side of a segment.

Treat results as a gate, not a foregone conclusion:
- Compare per-operation time first; allocation reduction alone does not qualify.
- Inspect every transform/keyframe/cohort size for regressions, not only the aggregate.
- The benchmark's global setup checks prepared output against the reference evaluator for every fixture agent, including segments with left-only and right-only transforms. Extend this validation if the fixture changes before considering production adoption.
- Keep immutable `EvaluatedPose` snapshots as the compatibility/reference contract unless a separately measured design proves a safe replacement.

No production optimization is claimed until the workflow has produced benchmark evidence and correctness has been established.

### Latest prepared-evaluation measurements — 2026-12-12

Exact benchmark source: [commit 22f6e24](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/commit/22f6e24c2a9d169a40df4635c26d531e79d9501f). [Benchmark run #48948264685](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/48948264685) completed successfully: 36 measurements, correctness validation before timing, and raw report/provenance uploaded as [artifact 16605469824](https://github.com/TrentBest/TheSingularityWorkshop.Gestures/actions/runs/48948264685/artifacts/16605469824) (SHA-256 `329d10affada43481f71f2b43a1d60b6b8a5c60ec7cd842562e01544a10700c5`).

Representative 10,000-agent results:

| Transforms | Keyframes | Existing immutable evaluator | Prepared prototype | Speedup | Managed allocation: existing → prepared |
|---:|---:|---:|---:|---:|---:|
| 6 | 2 | 7.106 ms | 1.504 ms | 4.72x | 8,160,000 B → 0 B |
| 12 | 4 | 19.176 ms | 3.105 ms | 6.17x | 24,880,023 B → 0 B |
| 24 | 8 | 37.519 ms | 6.078 ms | 6.17x | 46,480,053 B → 0 B |

The prepared path writes to per-agent dictionaries allocated in global setup; zero bytes means zero managed allocation in the timed method, not zero memory use or zero preparation cost. The prepared implementation remains nested inside the benchmark project and is not a production API or a package optimization. Its global setup compares every agent against the immutable evaluator across seven elapsed-time samples (including segment boundaries and clamped endpoints) before allowing the benchmark to run.

Environment: Ubuntu 24.04.5 LTS, Intel Xeon 6975P-C (one CPU allocation, two physical/four logical cores), .NET SDK 10.0.405, .NET 10.0.16, x64 RyuJIT AVX-512, BenchmarkDotNet 0.14.0, Release. BenchmarkDotNet reported multimodal distributions and removed outliers for some baseline cases; treat these as workload/runner-specific measurements, not desktop guarantees. The full 36-case raw output and machine/runtime provenance are in the artifact.

This is strong evidence to continue the prepared-execution investigation, not permission to replace the production evaluator. Next gate: move the prepared plan into a separately reviewable prototype or internal implementation slice, preserve parity over the full golden-vector corpus, measure preparation cost separately, and run end-to-end tests before any public API decision.

## Scope boundary

This report records measured benchmark evidence and the adopted performance policy. It does not claim a production optimization, GPU evaluator, articulated rig solver, Physics integration, or population batch engine.
