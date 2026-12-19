using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureMotionTraceSamplerTests
{
    [Fact]
    public void BuildsOneOrderedTrackPerNamedTransformAndRetainsSolidPoseSnapshots()
    {
        var definition = CreateGesture();
        var trace = GestureMotionTraceSampler.Sample(definition, durationSeconds: 2d, sampleCount: 5);

        Assert.Equal(5, trace.Poses.Count);
        Assert.Equal(new[] { "head", "root", "tail" }, trace.Tracks.Select(track => track.TransformName));
        Assert.Equal(trace.Tracks.Count, trace.TracksByTransform.Count);

        for (var sampleIndex = 0; sampleIndex < trace.Poses.Count; sampleIndex++)
        {
            var expectedElapsed = sampleIndex * 0.5d;
            foreach (var track in trace.Tracks)
            {
                var point = track.Points[sampleIndex];
                Assert.Equal(expectedElapsed, point.ElapsedSeconds, 12);
                Assert.Equal(trace.Poses[sampleIndex].NormalizedProgress, point.GestureProgress, 12);
                Assert.Equal(trace.Poses[sampleIndex].TransformProgress[track.TransformName], point.TrackProgress, 12);
                Assert.Equal(
                    trace.Poses[sampleIndex].LocalTransforms[track.TransformName],
                    point.LocalTransform);
            }
        }
    }


    [Fact]
    public void PreservesMissingTransformIntervalsAsGapsInsteadOfInventingPositions()
    {
        var definition = new GestureDefinition("sparse-track.fixture",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity,
                ["tail"] = new PoseTransform(new Vector3(0f, 0f, -1f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(0.25d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity,
                ["tail"] = new PoseTransform(new Vector3(0f, 0f, -0.5f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(0.5d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity
            }),
            new GestureKeyframe(0.75d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity,
                ["tail"] = new PoseTransform(new Vector3(0f, 0f, 1f), Quaternion.Identity, Vector3.One)
            })
        ]);

        var trace = GestureMotionTraceSampler.Sample(definition, 1d, 9);
        var tail = trace.TracksByTransform["tail"];

        Assert.Equal(7, tail.Points.Count);
        Assert.Equal(new[] { 0d, 0.125d, 0.25d, 0.375d, 0.5d, 0.875d, 1d },
            tail.Points.Select(point => point.ElapsedSeconds));
        Assert.DoesNotContain("tail", trace.Poses[5].LocalTransforms.Keys);
        Assert.DoesNotContain("tail", trace.Poses[6].LocalTransforms.Keys);
    }

    [Fact]
    public void IncludesBothElapsedTimeEndpoints()
    {
        var trace = GestureMotionTraceSampler.Sample(CreateGesture(), 3d, 7);

        Assert.Equal(0d, trace.TracksByTransform["root"].Points[0].ElapsedSeconds);
        Assert.Equal(3d, trace.TracksByTransform["root"].Points[^1].ElapsedSeconds);
        Assert.Equal(0d, trace.Poses[0].NormalizedProgress);
        Assert.Equal(1d, trace.Poses[^1].NormalizedProgress);
    }

    [Fact]
    public void RepeatedSamplingWithSameIdentityAndVariationIsDeterministic()
    {
        var variation = new GestureVariation
        {
            MaximumSpeedDeviation = 0.12d,
            MaximumLateralOffset = 0.08f,
            MaximumLocalTranslationAmplitudeDeviation = 0.1f
        };

        var first = GestureMotionTraceSampler.Sample(CreateGesture(), 2d, 31, variation, 0xBADDCAFEUL);
        var second = GestureMotionTraceSampler.Sample(CreateGesture(), 2d, 31, variation, 0xBADDCAFEUL);

        Assert.Equal(first.Poses.Count, second.Poses.Count);
        Assert.Equal(first.Tracks.Select(track => track.TransformName),
            second.Tracks.Select(track => track.TransformName));
        for (var index = 0; index < first.Poses.Count; index++)
        {
            Assert.Equal(first.Poses[index].NormalizedProgress, second.Poses[index].NormalizedProgress);
            Assert.Equal(first.Poses[index].TransformProgress.OrderBy(pair => pair.Key),
                second.Poses[index].TransformProgress.OrderBy(pair => pair.Key));
            Assert.Equal(first.Poses[index].RootOffset, second.Poses[index].RootOffset);
            Assert.Equal(first.Poses[index].LocalTransforms.OrderBy(pair => pair.Key),
                second.Poses[index].LocalTransforms.OrderBy(pair => pair.Key));
        }
    }

    [Fact]
    public void DoesNotMutateDefinitionAcrossRepeatedSampling()
    {
        var definition = CreateGesture();
        var first = GestureMotionTraceSampler.Sample(definition, 1d, 9);
        var second = GestureMotionTraceSampler.Sample(definition, 1d, 9);

        Assert.Equal(first.Poses.Select(pose => pose.LocalTransforms["root"]),
            second.Poses.Select(pose => pose.LocalTransforms["root"]));
        Assert.Equal(0d, definition.Keyframes[0].Time);
        Assert.Equal(1d, definition.Keyframes[^1].Time);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4097)]
    public void RejectsSampleCountsOutsideTheBoundedRange(int sampleCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GestureMotionTraceSampler.Sample(CreateGesture(), 1d, sampleCount));
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void RejectsInvalidDuration(double durationSeconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GestureMotionTraceSampler.Sample(CreateGesture(), durationSeconds, 2));
    }


    [Fact]
    public void PerTrackPhaseAndAmplitudeRangesProduceIndependentMathematicalMotion()
    {
        var definition = new GestureDefinition("track-ranges.fixture",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["root"] = PoseTransform.Identity,
                ["striking-foot"] = PoseTransform.Identity
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One),
                ["striking-foot"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        ]);
        var variation = new GestureVariation
        {
            TrackProfile = new GestureTrackVariationProfile(
            [
                new GestureTrackVariationRange(
                    "striking-foot",
                    minimumProgressOffset: 0.2d,
                    maximumProgressOffset: 0.2d,
                    minimumTranslationAmplitude: 0.5f,
                    maximumTranslationAmplitude: 0.5f)
            ])
        };

        var pose = GestureEvaluator.Evaluate(definition, 0.5d, 1d, variation, identitySeed: 123UL);

        Assert.Equal(0.5d, pose.NormalizedProgress, 6);
        Assert.Equal(0.5d, pose.TransformProgress["root"], 6);
        Assert.Equal(0.7d, pose.TransformProgress["striking-foot"], 6);
        Assert.Equal(5f, pose.LocalTransforms["root"].Position.X, 5);
        Assert.Equal(3.5f, pose.LocalTransforms["striking-foot"].Position.X, 5);
    }

    [Fact]
    public void PerTrackPhaseRangesVaryDeterministicallyWithinDeclaredBounds()
    {
        var definition = new GestureDefinition("track-phase.fixture",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["left-foot"] = PoseTransform.Identity
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["left-foot"] = new PoseTransform(new Vector3(1f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        ]);
        var variation = new GestureVariation
        {
            TrackProfile = new GestureTrackVariationProfile(
            [
                new GestureTrackVariationRange("left-foot", -0.08d, 0.08d)
            ])
        };

        var first = GestureEvaluator.Evaluate(definition, 0.5d, 1d, variation, 17UL);
        var repeated = GestureEvaluator.Evaluate(definition, 0.5d, 1d, variation, 17UL);

        Assert.Equal(first.TransformProgress["left-foot"], repeated.TransformProgress["left-foot"]);
        Assert.InRange(first.TransformProgress["left-foot"], 0.42d, 0.58d);
    }


    [Fact]
    public void PerTrackPhaseAndAmplitudeStayInsideTheirDeclaredRangesAcrossIdentities()
    {
        var definition = new GestureDefinition("track-range-bounds.fixture",
        [
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["ankle"] = PoseTransform.Identity
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["ankle"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        ]);
        var variation = new GestureVariation
        {
            TrackProfile = new GestureTrackVariationProfile(
            [
                new GestureTrackVariationRange("ankle", -0.1d, 0.1d, 0.8f, 1.2f, 0.8d, 1.2d)
            ])
        };
        var observedProgress = new HashSet<double>();

        for (ulong seed = 0; seed < 256; seed++)
        {
            var pose = GestureEvaluator.Evaluate(definition, 0.5d, 1d, variation, seed);
            var progress = pose.TransformProgress["ankle"];
            var x = pose.LocalTransforms["ankle"].Position.X;
            observedProgress.Add(progress);

            Assert.InRange(progress, 0.3d, 0.7d);
            Assert.InRange(x, 2.4f, 8.4f);
        }

        Assert.True(observedProgress.Count > 1);
    }

    [Theory]
    [InlineData(-1.1d, 0d, 1f, 1f)]
    [InlineData(0.2d, 0.1d, 1f, 1f)]
    [InlineData(0d, 0d, -0.1f, 1f)]
    [InlineData(0d, 0d, 1.1f, 1f)]
    public void RejectsInvalidPerTrackVariationRanges(
        double minimumProgressOffset,
        double maximumProgressOffset,
        float minimumTranslationAmplitude,
        float maximumTranslationAmplitude)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GestureTrackVariationRange(
            "invalid-track",
            minimumProgressOffset,
            maximumProgressOffset,
            minimumTranslationAmplitude,
            maximumTranslationAmplitude));
    }


    [Theory]
    [InlineData(0d, 1d)]
    [InlineData(1.1d, 1d)]
    public void RejectsInvalidPerTrackSpeedRanges(double minimumSpeedMultiplier, double maximumSpeedMultiplier)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new GestureTrackVariationRange(
            "invalid-speed",
            minimumSpeedMultiplier: minimumSpeedMultiplier,
            maximumSpeedMultiplier: maximumSpeedMultiplier));
    }

    [Fact]
    public void RejectsDuplicatePerTrackVariationRanges()
    {
        Assert.Throws<ArgumentException>(() => new GestureTrackVariationProfile(
        [
            new GestureTrackVariationRange("left-foot"),
            new GestureTrackVariationRange("left-foot")
        ]));
    }

    private static GestureDefinition CreateGesture()
    {
        var start = new Dictionary<string, PoseTransform>
        {
            ["root"] = PoseTransform.Identity,
            ["head"] = new(new Vector3(0f, 1f, 0f), Quaternion.Identity, Vector3.One),
            ["tail"] = new(new Vector3(0f, 0f, -1f), Quaternion.Identity, Vector3.One)
        };
        var middle = new Dictionary<string, PoseTransform>
        {
            ["root"] = new(new Vector3(0f, 0.5f, 1f), Quaternion.Identity, Vector3.One),
            ["head"] = new(new Vector3(0f, 1.4f, 1f),
                Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.3f), Vector3.One),
            ["tail"] = new(new Vector3(0f, 0.2f, -0.5f), Quaternion.Identity, Vector3.One)
        };
        var end = new Dictionary<string, PoseTransform>
        {
            ["root"] = new(new Vector3(0f, 0f, 2f), Quaternion.Identity, Vector3.One),
            ["head"] = new(new Vector3(0f, 1f, 2f), Quaternion.Identity, Vector3.One),
            ["tail"] = new(new Vector3(0f, 0f, 0f), Quaternion.Identity, Vector3.One)
        };

        return new GestureDefinition("trace.fixture",
        [
            new GestureKeyframe(0d, start),
            new GestureKeyframe(0.5d, middle),
            new GestureKeyframe(1d, end)
        ]);
    }
}
