using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Numerics;
using TheSingularityWorkshop.Gestures;

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);

public abstract class HierarchyBenchmarkBase
{
    private StatefulJointNode _fullRoot = null!;
    private StatefulJointNode _incrementalRoot = null!;
    private StatefulJointNode _leafChangeRoot = null!;
    private StatefulHinge _leafChangeHinge = null!;
    private float _nextLeafAngle = 0.1f;

    protected abstract int NodeCount { get; }
    protected abstract StatefulJointNode BuildHierarchy(string prefix, out StatefulHinge leafHinge);

    [GlobalSetup]
    public void Setup()
    {
        _fullRoot = BuildHierarchy("full", out _);
        _incrementalRoot = BuildHierarchy("incremental", out _);
        _leafChangeRoot = BuildHierarchy("leaf-change", out _leafChangeHinge);

        _fullRoot.EvaluateFull(Vector2.Zero);
        _incrementalRoot.EvaluateIncremental(Vector2.Zero);
        _leafChangeRoot.EvaluateIncremental(Vector2.Zero);
    }

    [Benchmark(Baseline = true)]
    public int FullReevaluation()
    {
        _fullRoot.EvaluateFull(Vector2.Zero);
        return NodeCount;
    }

    [Benchmark]
    public int IncrementalNoOp() => _incrementalRoot.EvaluateIncremental(Vector2.Zero);

    [Benchmark]
    public int IncrementalLeafChange()
    {
        _nextLeafAngle = -_nextLeafAngle;
        _leafChangeHinge.Advance(_nextLeafAngle, 1f, 1f);
        return _leafChangeRoot.EvaluateIncremental(Vector2.Zero);
    }

    protected static StatefulJointNode NewNode(string name) =>
        new(name, 1f, new StatefulHinge(0f, -MathF.PI, MathF.PI));
}

[MemoryDiagnoser]
public class ChainHierarchyBenchmarks : HierarchyBenchmarkBase
{
    [Params(10, 100, 1000)]
    public int JointCount { get; set; }

    protected override int NodeCount => JointCount;

    protected override StatefulJointNode BuildHierarchy(string prefix, out StatefulHinge leafHinge)
    {
        var root = NewNode($"{prefix}-0");
        var current = root;
        leafHinge = root.Hinge;
        for (var i = 1; i < JointCount; i++)
        {
            var child = NewNode($"{prefix}-{i}");
            current.AddChild(child);
            current = child;
            leafHinge = child.Hinge;
        }

        return root;
    }
}

[MemoryDiagnoser]
public class BranchingHierarchyBenchmarks : HierarchyBenchmarkBase
{
    [Params(10, 100, 1000, 10000)]
    public int JointCount { get; set; }

    protected override int NodeCount => JointCount;

    protected override StatefulJointNode BuildHierarchy(string prefix, out StatefulHinge leafHinge)
    {
        var nodes = new StatefulJointNode[JointCount];
        for (var i = 0; i < nodes.Length; i++)
            nodes[i] = NewNode($"{prefix}-{i}");

        for (var i = 1; i < nodes.Length; i++)
            nodes[(i - 1) / 2].AddChild(nodes[i]);

        leafHinge = nodes[^1].Hinge;
        return nodes[0];
    }
}


/// <summary>
/// Measures CPU reference pose evaluation at crowd scale with samples prepared before timing.
/// This isolates evaluator cost; it does not measure keyed RNG sampling, physics, rigging, or rendering.
/// </summary>
[MemoryDiagnoser]
public class CrowdGestureEvaluationBenchmarks
{
    private GestureDefinition _march = null!;
    private GestureVariationSample[] _samples = null!;
    private readonly GestureVariation _variation = new()
    {
        MaximumSpeedDeviation = 0.08d,
        MaximumLateralOffset = 0.12f
    };

    [Params(1_000, 10_000, 100_000, 1_000_000)]
    public int AgentCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _march = new GestureDefinition("benchmark.march.reference", new[]
        {
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity
            }),
            new GestureKeyframe(0.5d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(0f, 0.5f, 0f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(0f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        });

        // Deterministic, bounded fixture samples are prepared outside the timed benchmark.
        // They are not an RNG implementation and do not stand in for Physics.Squirrel3Keyed.
        _samples = new GestureVariationSample[AgentCount];
        for (var i = 0; i < _samples.Length; i++)
        {
            var speedUnit = ((i * 613L) % 997L) / 997d;
            var lateralUnit = ((i * 389L + 17L) % 991L) / 991d;
            _samples[i] = new GestureVariationSample(speedUnit, lateralUnit);
        }
        _variation.Validate();
    }

    [Benchmark(Baseline = true)]
    public double SharedPoseEvaluation()
    {
        var checksum = 0d;
        for (var i = 0; i < AgentCount; i++)
            checksum += GestureEvaluator.Evaluate(_march, 0.375d, 1d).NormalizedProgress;
        return checksum;
    }

    [Benchmark]
    public double PerAgentVariationEvaluation()
    {
        var checksum = 0d;
        for (var i = 0; i < AgentCount; i++)
            checksum += GestureEvaluator.EvaluateWithSample(
                _march, 0.375d, 1d, _samples[i], _variation).NormalizedProgress;
        return checksum;
    }
}


/// <summary>
/// Measures the composed soldier-procedure and marching-cohesion path over a stable-ID cohort.
/// Samples are prepared outside timing; this does not measure Physics keyed sampling, locomotion,
/// collision, rig application, rendering, or GPU execution.
/// </summary>
[MemoryDiagnoser]
public class MarchingSoldierCohortBenchmarks
{
    private GestureDefinition _procedure = null!;
    private MarchingCohesionProgression _progression = null!;
    private ulong[] _identities = null!;
    private Dictionary<ulong, GestureVariationSample> _samples = null!;
    private GestureVariationSample[] _sampleValues = null!;
    private MarchingCohesionState[] _arrayStates = null!;

    [Params(1_000, 10_000, 100_000)]
    public int AgentCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _procedure = CreateTacticalAdvance();
        _progression = new MarchingCohesionProgression(
            new GestureVariation { MaximumSpeedDeviation = 0.2d, MaximumLateralOffset = 0.4f },
            new GestureVariation { MaximumSpeedDeviation = 0.025d, MaximumLateralOffset = 0.05f },
            0.8d);

        _identities = new ulong[AgentCount];
        _samples = new Dictionary<ulong, GestureVariationSample>(AgentCount);
        _sampleValues = new GestureVariationSample[AgentCount];
        _arrayStates = new MarchingCohesionState[AgentCount];
        for (var i = 0; i < AgentCount; i++)
        {
            var identity = 0x534F4C4449455200UL + (ulong)i;
            _identities[i] = identity;

            // Deterministic fixture samples are keyed by stable identity and precomputed outside timing.
            // This is sample preparation, not an RNG and not a substitute for Physics.Squirrel3Keyed.
            var speedUnit = ((identity * 613UL) % 997UL) / 997d;
            var lateralUnit = (((identity * 389UL) + 17UL) % 991UL) / 991d;
            var sample = new GestureVariationSample(speedUnit, lateralUnit);
            _samples.Add(identity, sample);
            _sampleValues[i] = sample;
        }
    }

    [Benchmark]
    public double SixStepSoldierProcedureCohort()
    {
        var states = new Dictionary<ulong, MarchingCohesionState>(AgentCount);
        foreach (var identity in _identities)
            states.Add(identity, _progression.Start());

        var checksum = 0d;
        for (var step = 0; step < 6; step++)
        {
            foreach (var identity in _identities)
            {
                var state = states[identity];
                var sample = _samples[identity];
                var earlyPartial = state.Evaluate(_procedure, 0.25d, 1d, sample);
                var latePartial = state.Evaluate(_procedure, 0.75d, 1d, sample);
                checksum += earlyPartial.NormalizedProgress + latePartial.NormalizedProgress;
                checksum += earlyPartial.RootOffset.X + latePartial.RootOffset.X;
                states[identity] = state.CompleteMarchStep();
            }
        }

        return checksum;
    }

    /// <summary>
    /// Measures the same six-step procedure with contiguous state/sample storage.
    /// This isolates population-container overhead from the immutable pose-output allocations.
    /// </summary>
    [Benchmark]
    public double SixStepSoldierCohortArrayIndexed()
    {
        for (var i = 0; i < _arrayStates.Length; i++)
            _arrayStates[i] = _progression.Start();

        var checksum = 0d;
        for (var step = 0; step < 6; step++)
        {
            for (var i = 0; i < _identities.Length; i++)
            {
                var state = _arrayStates[i];
                var sample = _sampleValues[i];
                var earlyPartial = state.Evaluate(_procedure, 0.25d, 1d, sample);
                var latePartial = state.Evaluate(_procedure, 0.75d, 1d, sample);
                checksum += earlyPartial.NormalizedProgress + latePartial.NormalizedProgress;
                checksum += earlyPartial.RootOffset.X + latePartial.RootOffset.X;
                _arrayStates[i] = state.CompleteMarchStep();
            }
        }

        return checksum;
    }

    private static GestureDefinition CreateTacticalAdvance()
    {
        static PoseTransform At(float x, float y, float z) =>
            new(new Vector3(x, y, z), Quaternion.Identity, Vector3.One);

        static GestureKeyframe Frame(double time, params (string Name, PoseTransform Transform)[] values) =>
            new(time, values.ToDictionary(value => value.Name, value => value.Transform, StringComparer.Ordinal));

        return new GestureDefinition(
            "soldier.tactical-advance",
            [
                Frame(0.0,
                    ("root", At(0, 0, 0)),
                    ("pelvis", At(0, 0.9f, 0)),
                    ("left_foot", At(-0.12f, 0, 0)),
                    ("right_foot", At(0.12f, 0, 0)),
                    ("left_hand", At(-0.25f, 1.15f, 0.25f)),
                    ("right_hand", At(0.25f, 1.15f, 0.25f))),
                Frame(0.5,
                    ("root", At(0, 0, 0.45f)),
                    ("pelvis", At(0, 0.88f, 0.45f)),
                    ("left_foot", At(-0.12f, 0, 0.62f)),
                    ("right_foot", At(0.12f, 0, 0.28f)),
                    ("left_hand", At(-0.25f, 1.13f, 0.7f)),
                    ("right_hand", At(0.25f, 1.13f, 0.7f))),
                Frame(1.0,
                    ("root", At(0, 0, 0.9f)),
                    ("pelvis", At(0, 0.9f, 0.9f)),
                    ("left_foot", At(-0.12f, 0, 0.78f)),
                    ("right_foot", At(0.12f, 0, 1.02f)),
                    ("left_hand", At(-0.25f, 1.15f, 1.15f)),
                    ("right_hand", At(0.25f, 1.15f, 1.15f)))
            ],
            [
                new GestureAnchor("weapon-support", "left_hand", At(0, 0, 0)),
                new GestureAnchor("weapon-control", "right_hand", At(0, 0, 0))
            ]);
    }
}


/// <summary>
/// Isolates construction allocation, steady-state lookup, and combined cost for the current
/// dictionary-backed immutable pose map and a compact array-backed IReadOnlyDictionary prototype.
/// This is a benchmark-only representation; it does not alter the runtime API.
/// </summary>
[MemoryDiagnoser]
public class PoseOutputRepresentationBenchmarks
{
    private string[] _names = null!;
    private PoseTransform[] _values = null!;
    private IReadOnlyDictionary<string, PoseTransform> _dictionaryMap = null!;
    private IReadOnlyDictionary<string, PoseTransform> _arrayBackedMap = null!;
    private IReadOnlyDictionary<string, PoseTransform> _sortedArrayBackedMap = null!;

    [Params(6, 12, 24)]
    public int TransformCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _names = Enumerable.Range(0, TransformCount)
            .Select(index => $"joint-{index}")
            .ToArray();
        _values = Enumerable.Range(0, TransformCount)
            .Select(index => new PoseTransform(
                new Vector3(index * 0.1f, index * 0.05f, index * -0.025f),
                Quaternion.Identity,
                Vector3.One))
            .ToArray();

        _dictionaryMap = CreateDictionaryMap();
        _arrayBackedMap = CreateArrayBackedMap();
        _sortedArrayBackedMap = CreateSortedArrayBackedMap();
    }

    [Benchmark(Baseline = true)]
    public IReadOnlyDictionary<string, PoseTransform> DictionaryAndReadOnlyWrapper() =>
        CreateDictionaryMap();

    [Benchmark]
    public IReadOnlyDictionary<string, PoseTransform> ArrayBackedReadOnlyMap() =>
        CreateArrayBackedMap();

    [Benchmark]
    public int DictionaryLookup()
    {
        var checksum = 0;
        foreach (var name in _names)
            if (_dictionaryMap.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    [Benchmark]
    public int ArrayBackedLookup()
    {
        var checksum = 0;
        foreach (var name in _names)
            if (_arrayBackedMap.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    [Benchmark]
    public int SortedArrayBackedLookup()
    {
        var checksum = 0;
        foreach (var name in _names)
            if (_sortedArrayBackedMap.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    [Benchmark]
    public IReadOnlyDictionary<string, PoseTransform> SortedArrayBackedReadOnlyMap() =>
        CreateSortedArrayBackedMap();

    [Benchmark]
    public int SortedArrayBackedConstructionAndLookup()
    {
        var map = CreateSortedArrayBackedMap();
        var checksum = 0;
        foreach (var name in _names)
            if (map.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    [Benchmark]
    public int DictionaryConstructionAndLookup()
    {
        var map = CreateDictionaryMap();
        var checksum = 0;
        foreach (var name in _names)
            if (map.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    [Benchmark]
    public int ArrayBackedConstructionAndLookup()
    {
        var map = CreateArrayBackedMap();
        var checksum = 0;
        foreach (var name in _names)
            if (map.TryGetValue(name, out var value))
                checksum += value.Position.GetHashCode();
        return checksum;
    }

    private IReadOnlyDictionary<string, PoseTransform> CreateDictionaryMap()
    {
        var values = new Dictionary<string, PoseTransform>(TransformCount, StringComparer.Ordinal);
        for (var i = 0; i < TransformCount; i++)
            values.Add(_names[i], _values[i]);

        return new System.Collections.ObjectModel.ReadOnlyDictionary<string, PoseTransform>(values);
    }

    private IReadOnlyDictionary<string, PoseTransform> CreateArrayBackedMap()
    {
        var entries = new KeyValuePair<string, PoseTransform>[TransformCount];
        for (var i = 0; i < TransformCount; i++)
            entries[i] = new KeyValuePair<string, PoseTransform>(_names[i], _values[i]);

        return new ArrayBackedPoseMap(entries);
    }

    private IReadOnlyDictionary<string, PoseTransform> CreateSortedArrayBackedMap()
    {
        var entries = new KeyValuePair<string, PoseTransform>[TransformCount];
        for (var i = 0; i < TransformCount; i++)
            entries[i] = new KeyValuePair<string, PoseTransform>(_names[i], _values[i]);

        Array.Sort(entries, static (left, right) =>
            StringComparer.Ordinal.Compare(left.Key, right.Key));
        return new ArrayBackedPoseMap(entries, sorted: true);
    }

    private sealed class ArrayBackedPoseMap : IReadOnlyDictionary<string, PoseTransform>
    {
        private readonly KeyValuePair<string, PoseTransform>[] _entries;
        private readonly bool _sorted;

        public ArrayBackedPoseMap(
            KeyValuePair<string, PoseTransform>[] entries,
            bool sorted = false)
        {
            _entries = entries ?? throw new ArgumentNullException(nameof(entries));
            _sorted = sorted;
        }

        public int Count => _entries.Length;
        public IEnumerable<string> Keys
        {
            get
            {
                foreach (var entry in _entries)
                    yield return entry.Key;
            }
        }

        public IEnumerable<PoseTransform> Values
        {
            get
            {
                foreach (var entry in _entries)
                    yield return entry.Value;
            }
        }

        public PoseTransform this[string key] =>
            TryGetValue(key, out var value)
                ? value
                : throw new KeyNotFoundException($"The transform '{key}' does not exist.");

        public bool ContainsKey(string key) => TryGetValue(key, out _);

        public bool TryGetValue(string key, out PoseTransform value)
        {
            if (_sorted)
            {
                var low = 0;
                var high = _entries.Length - 1;
                while (low <= high)
                {
                    var middle = low + ((high - low) / 2);
                    var comparison = StringComparer.Ordinal.Compare(_entries[middle].Key, key);
                    if (comparison == 0)
                    {
                        value = _entries[middle].Value;
                        return true;
                    }

                    if (comparison < 0)
                        low = middle + 1;
                    else
                        high = middle - 1;
                }
            }
            else
            {
                foreach (var entry in _entries)
                {
                    if (!StringComparer.Ordinal.Equals(entry.Key, key))
                        continue;

                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }

        public IEnumerator<KeyValuePair<string, PoseTransform>> GetEnumerator() =>
            ((IEnumerable<KeyValuePair<string, PoseTransform>>)_entries).GetEnumerator();

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() =>
            _entries.GetEnumerator();
    }
}
