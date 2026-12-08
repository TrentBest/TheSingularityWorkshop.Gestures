using System.Numerics;
using BenchmarkDotNet.Attributes;
using TheSingularityWorkshop.Gestures;

/// <summary>
/// Benchmark-only prepared evaluator prototype. It compiles each adjacent keyframe's transform
/// union once, then writes interpolated values into a caller-owned per-agent dictionary.
/// It is deliberately not production API until measurements prove the execution path is faster.
/// </summary>
[MemoryDiagnoser]
public class PreparedGestureEvaluationBenchmarks
{
    private GestureDefinition _definition = null!;
    private PreparedGesturePlan _plan = null!;
    private GestureVariationSample[] _samples = null!;
    private Dictionary<string, PoseTransform>[] _workspaces = null!;
    private GestureVariation _variation = null!;

    [Params(6, 12, 24)]
    public int TransformCount { get; set; }

    [Params(2, 4, 8)]
    public int KeyframeCount { get; set; }

    [Params(1_000, 10_000)]
    public int AgentCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _definition = CreateDefinition(TransformCount, KeyframeCount);
        _plan = new PreparedGesturePlan(_definition);
        _variation = new GestureVariation
        {
            MaximumSpeedDeviation = 0.08d,
            MaximumLateralOffset = 0.12f
        };
        _samples = new GestureVariationSample[AgentCount];
        _workspaces = new Dictionary<string, PoseTransform>[AgentCount];

        for (var agent = 0; agent < AgentCount; agent++)
        {
            _samples[agent] = new GestureVariationSample(
                ((agent * 613L) % 997L) / 997d,
                ((agent * 389L + 17L) % 991L) / 991d);
            _workspaces[agent] = new Dictionary<string, PoseTransform>(
                TransformCount, StringComparer.Ordinal);
        }

        ValidatePreparedOutputAgainstReference();
    }

    /// <summary>
    /// Refuses to benchmark the prepared prototype unless it matches the immutable CPU
    /// reference across segment boundaries, clamped endpoints, and every local transform.
    /// It also guards the reference evaluator's separate root-offset calculation.
    /// </summary>
    private void ValidatePreparedOutputAgainstReference()
    {
        var elapsedSamples = new[] { 0d, 0.125d, 0.375d, 0.625d, 0.875d, 1d, 1.25d };
        for (var agent = 0; agent < AgentCount; agent++)
        {
            foreach (var elapsed in elapsedSamples)
            {
                var sample = _samples[agent];
                var expected = GestureEvaluator.EvaluateWithSample(
                    _definition, elapsed, 1d, sample, _variation);
                var actualProgress = _plan.EvaluateInto(
                    elapsed, 1d, sample, _variation, _workspaces[agent]);

                if (actualProgress != expected.NormalizedProgress)
                    throw new InvalidOperationException(
                        $"Prepared evaluator progress mismatch for agent {agent} at {elapsed:R}s.");

                if (_workspaces[agent].Count != expected.LocalTransforms.Count)
                    throw new InvalidOperationException(
                        $"Prepared evaluator transform count mismatch for agent {agent} at {elapsed:R}s.");

                foreach (var pair in expected.LocalTransforms)
                {
                    if (!_workspaces[agent].TryGetValue(pair.Key, out var actual) ||
                        actual != pair.Value)
                        throw new InvalidOperationException(
                            $"Prepared evaluator transform mismatch for '{pair.Key}', agent {agent}, at {elapsed:R}s.");
                }

                var expectedLateral = (float)((sample.LateralUnit * 2d - 1d) *
                    _variation.MaximumLateralOffset);
                if (expected.RootOffset != new Vector3(expectedLateral, 0f, 0f))
                    throw new InvalidOperationException(
                        $"Reference evaluator root-offset fixture changed for agent {agent}.");
            }
        }
    }
    }

    [Benchmark(Baseline = true)]
    public double ExistingImmutableEvaluator()
    {
        var checksum = 0d;
        for (var agent = 0; agent < AgentCount; agent++)
        {
            var pose = GestureEvaluator.EvaluateWithSample(
                _definition, 0.375d, 1d, _samples[agent], _variation);
            checksum += pose.LocalTransforms["joint-0"].Position.X + pose.NormalizedProgress;
        }

        return checksum;
    }

    [Benchmark]
    public double PreparedPlanWithPreallocatedPerAgentMaps()
    {
        var checksum = 0d;
        for (var agent = 0; agent < AgentCount; agent++)
        {
            var progress = _plan.EvaluateInto(
                0.375d, 1d, _samples[agent], _variation, _workspaces[agent]);
            checksum += _workspaces[agent]["joint-0"].Position.X + progress;
        }

        return checksum;
    }

    private static GestureDefinition CreateDefinition(int transformCount, int keyframeCount)
    {
        var frames = new GestureKeyframe[keyframeCount];
        for (var frame = 0; frame < keyframeCount; frame++)
        {
            var transforms = new Dictionary<string, PoseTransform>(
                transformCount, StringComparer.Ordinal);
            for (var joint = 0; joint < transformCount; joint++)
            {
                if (joint != 0 && (joint + frame) % 5 == 0)
                    continue;

                var x = joint * 0.1f + frame * 0.25f;
                transforms.Add(
                    $"joint-{joint}",
                    new PoseTransform(new Vector3(x, frame * 0.05f, 0f),
                        Quaternion.Identity, Vector3.One));
            }

            frames[frame] = new GestureKeyframe(
                (double)frame / (keyframeCount - 1), transforms);
        }

        return new GestureDefinition("benchmark.prepared-evaluation", frames);
    }

    private sealed class PreparedGesturePlan
    {
        private readonly Segment[] _segments;
        private readonly double[] _times;

        public PreparedGesturePlan(GestureDefinition definition)
        {
            _times = definition.Keyframes.Select(frame => frame.Time).ToArray();
            _segments = new Segment[definition.Keyframes.Count - 1];

            for (var segmentIndex = 0; segmentIndex < _segments.Length; segmentIndex++)
            {
                var left = definition.Keyframes[segmentIndex];
                var right = definition.Keyframes[segmentIndex + 1];
                var transforms = new List<PreparedTransform>(
                    left.LocalTransforms.Count + right.LocalTransforms.Count);

                foreach (var pair in left.LocalTransforms)
                {
                    var to = right.LocalTransforms.TryGetValue(pair.Key, out var rightPose)
                        ? rightPose
                        : pair.Value;
                    transforms.Add(new PreparedTransform(pair.Key, pair.Value, to));
                }

                foreach (var pair in right.LocalTransforms)
                {
                    if (!left.LocalTransforms.ContainsKey(pair.Key))
                        transforms.Add(new PreparedTransform(pair.Key, pair.Value, pair.Value));
                }

                _segments[segmentIndex] = new Segment(
                    left.Time, right.Time, transforms.ToArray());
            }
        }

        public double EvaluateInto(
            double elapsedSeconds,
            double durationSeconds,
            GestureVariationSample sample,
            GestureVariation variation,
            Dictionary<string, PoseTransform> destination)
        {
            var speed = 1d + ((sample.SpeedUnit * 2d - 1d) * variation.MaximumSpeedDeviation);
            var progress = Math.Clamp(Math.Max(0d, elapsedSeconds) * speed / durationSeconds, 0d, 1d);

            var rightIndex = 1;
            while (rightIndex < _times.Length - 1 && _times[rightIndex] < progress)
                rightIndex++;

            var segment = _segments[rightIndex - 1];
            var length = segment.RightTime - segment.LeftTime;
            var amount = length <= 0d ? 1f : (float)((progress - segment.LeftTime) / length);

            destination.Clear();
            foreach (var transform in segment.Transforms)
            {
                destination.Add(transform.Name,
                    PoseTransform.Interpolate(transform.From, transform.To, amount));
            }

            return progress;
        }

        private sealed record Segment(
            double LeftTime,
            double RightTime,
            PreparedTransform[] Transforms);

        private readonly record struct PreparedTransform(
            string Name,
            PoseTransform From,
            PoseTransform To);
    }
}
