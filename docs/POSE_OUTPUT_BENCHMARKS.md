# Pose output representation benchmark

## Decision

Keep the production `EvaluatedPose.LocalTransforms` representation unchanged for now. The compact array-backed prototype reduced construction allocation, but its lookup and combined construction-plus-lookup costs were worse on every tested transform count. The sorted-array/binary-search variant was slower still. Neither prototype is justified as a runtime replacement by this evidence.

The benchmark-only experiments do establish a useful trade-off for a future representation study: compact storage can reduce bytes allocated per pose, but the dictionary remains materially faster for repeated name-based lookup at the small rig sizes measured here.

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

The allocation reduction does not compensate for the slower lookup in the measured combined workload.

## Next experiment

The next allocation investigation should focus on the per-evaluation output path rather than replacing dictionary lookup with a slower representation. In particular, measure the cost of the `ReadOnlyDictionary` wrapper around the evaluator-owned dictionary while preserving all existing observable guarantees:

- `EvaluatedPose` remains an immutable snapshot.
- Consumers continue to receive `IReadOnlyDictionary<string, PoseTransform>`.
- Attempts to mutate through `IDictionary<string, PoseTransform>` continue to fail.
- Left-only, shared, and right-only transform behavior remains unchanged.
- Deterministic reference vectors and CPU evaluator parity remain unchanged.

The existing `crowd` benchmark profile already uses `MemoryDiagnoser` for `GestureEvaluator` and `EvaluateWithSample`; run and retain that profile alongside any wrapper experiment before accepting a runtime change. Do not infer a population-scale improvement from this small-map microbenchmark.

## Scope boundary

This report records measured benchmark evidence only. It does not claim a production optimization, GPU evaluator, articulated rig solver, Physics integration, or population batch engine.
