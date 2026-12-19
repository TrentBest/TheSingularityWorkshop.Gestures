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
                Assert.Equal(trace.Poses[sampleIndex].NormalizedProgress, point.NormalizedProgress, 12);
                Assert.Equal(
                    trace.Poses[sampleIndex].LocalTransforms[track.TransformName],
                    point.LocalTransform);
            }
        }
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
