using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureEvaluatorTests
{
    [Fact]
    public void EvaluatesLinearPositionAtHalfProgress()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5, 1.0);
        Assert.Equal(0.5, pose.NormalizedProgress, 6);
        Assert.False(pose.IsComplete);
        Assert.Equal(new Vector3(5f, 0f, 0f), pose.LocalTransforms["root"].Position);
    }

    [Fact]
    public void ClampsProgressAtCompletion()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 3.0, 1.0);
        Assert.Equal(1.0, pose.NormalizedProgress);
        Assert.True(pose.IsComplete);
        Assert.Equal(new Vector3(10f, 0f, 0f), pose.LocalTransforms["root"].Position);
    }

    [Fact]
    public void SameIdentityAndInputsProduceSameVariation()
    {
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.15, MaximumLateralOffset = 0.2f };
        var first = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, variation, 1234);
        var second = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, variation, 1234);
        Assert.Equal(first.NormalizedProgress, second.NormalizedProgress);
        Assert.Equal(first.RootOffset, second.RootOffset);
        Assert.Equal(first.LocalTransforms["root"], second.LocalTransforms["root"]);
    }

    [Fact]
    public void DifferentIdentitySeedsCanProduceDifferentMotionWithinTheSameDeclaredBounds()
    {
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.1, MaximumLateralOffset = 0.25f };

        var first = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, variation, 0UL);
        var second = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, variation, 1UL);

        Assert.NotEqual(first.NormalizedProgress, second.NormalizedProgress);
        Assert.NotEqual(first.RootOffset.X, second.RootOffset.X);
        Assert.InRange(first.NormalizedProgress, 0.36, 0.44);
        Assert.InRange(second.NormalizedProgress, 0.36, 0.44);
        Assert.InRange(first.RootOffset.X, -0.25f, 0.25f);
        Assert.InRange(second.RootOffset.X, -0.25f, 0.25f);
    }

    [Fact]
    public void ZeroVariationIsIndependentOfIdentitySeed()
    {
        var first = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, GestureVariation.None, 0UL);
        var second = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, GestureVariation.None, 987654321UL);

        Assert.Equal(first.NormalizedProgress, second.NormalizedProgress);
        Assert.Equal(first.RootOffset, second.RootOffset);
        Assert.Equal(first.LocalTransforms["root"], second.LocalTransforms["root"]);
    }

    [Fact]
    public void FixedInputsMatchDeterministicReferenceVectors()
    {
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.1, MaximumLateralOffset = 0.25f };
        var vectors = new[]
        {
            (Seed: 0UL, Progress: 0.43066486465709142, LateralOffset: -0.034236001475745015),
            (Seed: 1UL, Progress: 0.40532492601378256, LateralOffset: 0.20629860179722659),
            (Seed: 1234UL, Progress: 0.41845332196324991, LateralOffset: 0.24507822290086051)
        };

        foreach (var vector in vectors)
        {
            var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.4, 1.0, variation, vector.Seed);
            Assert.Equal(vector.Progress, pose.NormalizedProgress, 12);
            Assert.Equal(vector.LateralOffset, pose.RootOffset.X, 6);
            Assert.Equal(0f, pose.RootOffset.Y);
            Assert.Equal(0f, pose.RootOffset.Z);
        }
    }

    [Fact]
    public void VariationStaysWithinConfiguredBounds()
    {
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.1, MaximumLateralOffset = 0.25f };
        for (ulong seed = 0; seed < 256; seed++)
        {
            var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5, 1.0, variation, seed);
            Assert.InRange(pose.NormalizedProgress, 0.45, 0.55);
            Assert.InRange(pose.RootOffset.X, -0.25f, 0.25f);
        }
    }

    [Fact]
    public void RejectsNullKeyframeEntries()
    {
        var frames = new GestureKeyframe[]
        {
            new(0d, new Dictionary<string, PoseTransform>()),
            null!,
            new(1d, new Dictionary<string, PoseTransform>())
        };

        var exception = Assert.Throws<ArgumentException>(() =>
            new GestureDefinition("invalid", frames));

        Assert.Contains("must not contain null entries", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsNonIncreasingKeyframeTimes()
    {
        var frames = new[]
        {
            new GestureKeyframe(0, new Dictionary<string, PoseTransform>()),
            new GestureKeyframe(0, new Dictionary<string, PoseTransform>()),
            new GestureKeyframe(1, new Dictionary<string, PoseTransform>())
        };
        Assert.Throws<ArgumentException>(() => new GestureDefinition("invalid", frames));
    }

    [Fact]
    public void RejectsMissingNormalizedEndpoints()
    {
        var frames = new[]
        {
            new GestureKeyframe(0.1, new Dictionary<string, PoseTransform>()),
            new GestureKeyframe(1, new Dictionary<string, PoseTransform>())
        };
        Assert.Throws<ArgumentException>(() => new GestureDefinition("invalid", frames));
    }

    [Fact]
    public void RejectsNonFinitePositionRotationAndScaleComponents()
    {
        Assert.Throws<ArgumentException>(() => new GestureKeyframe(0,
            new Dictionary<string, PoseTransform>
            {
                ["position"] = new PoseTransform(new Vector3(float.NaN, 0f, 0f), Quaternion.Identity, Vector3.One)
            }));
        Assert.Throws<ArgumentException>(() => new GestureKeyframe(0,
            new Dictionary<string, PoseTransform>
            {
                ["rotation"] = new PoseTransform(Vector3.Zero, new Quaternion(0f, float.PositiveInfinity, 0f, 1f), Vector3.One)
            }));
        Assert.Throws<ArgumentException>(() => new GestureKeyframe(0,
            new Dictionary<string, PoseTransform>
            {
                ["scale"] = new PoseTransform(Vector3.Zero, Quaternion.Identity, new Vector3(1f, float.NegativeInfinity, 1f))
            }));
    }

    [Fact]
    public void RejectsNonFiniteAnchorTransformComponents()
    {
        var anchor = new GestureAnchor("grip", "hand",
            new PoseTransform(new Vector3(0f, 0f, float.NaN), Quaternion.Identity, Vector3.One));
        Assert.Throws<ArgumentException>(() => anchor.Validate());
    }

    [Fact]
    public void NormalizesVeryLargeFiniteQuaternionComponentsWithoutOverflow()
    {
        var largeRotation = new Quaternion(float.MaxValue, float.MaxValue, float.MaxValue, float.MaxValue);
        var transform = new PoseTransform(Vector3.Zero, largeRotation, Vector3.One);

        var result = PoseTransform.Interpolate(transform, transform, 0.5f);

        Assert.True(float.IsFinite(result.Rotation.X));
        Assert.True(float.IsFinite(result.Rotation.Y));
        Assert.True(float.IsFinite(result.Rotation.Z));
        Assert.True(float.IsFinite(result.Rotation.W));
        Assert.InRange(result.Rotation.Length(), 0.9999f, 1.0001f);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(0.0000001f)]
    public void InterpolationUsesIdentityForZeroAndNearZeroQuaternions(float component)
    {
        var degenerate = new PoseTransform(
            Vector3.Zero,
            new Quaternion(component, 0f, 0f, 0f),
            Vector3.One);

        var target = new PoseTransform(
            Vector3.Zero,
            Quaternion.CreateFromAxisAngle(Vector3.UnitY, 1f),
            Vector3.One);

        var result = PoseTransform.Interpolate(degenerate, target, 0f);

        Assert.Equal(Quaternion.Identity, result.Rotation);
    }

    [Fact]
    public void DefensiveCopyProtectsKeyframeTransforms()
    {
        var transforms = new Dictionary<string, PoseTransform> { ["root"] = PoseTransform.Identity };
        var frame = new GestureKeyframe(0, transforms);
        transforms["root"] = new PoseTransform(Vector3.One, Quaternion.Identity, Vector3.One);
        Assert.Equal(Vector3.Zero, frame.LocalTransforms["root"].Position);
    }

    [Theory]
    [InlineData("humanoid", "hips", "left_hand")]
    [InlineData("quadruped", "spine", "front_left_paw")]
    [InlineData("mechanism", "base_hinge", "tool_tip")]
    public void EvaluatesNamedTransformsWithoutAssumingHumanoidBoneNames(
        string rigKind,
        string rootTransformName,
        string endpointTransformName)
    {
        var start = new Dictionary<string, PoseTransform>
        {
            [rootTransformName] = PoseTransform.Identity,
            [endpointTransformName] = PoseTransform.Identity
        };
        var end = new Dictionary<string, PoseTransform>
        {
            [rootTransformName] = new PoseTransform(
                new Vector3(2f, 0f, 0f), Quaternion.Identity, Vector3.One),
            [endpointTransformName] = new PoseTransform(
                new Vector3(0f, 4f, 0f), Quaternion.Identity, Vector3.One)
        };
        var definition = new GestureDefinition($"example.{rigKind}", new[]
        {
            new GestureKeyframe(0d, start),
            new GestureKeyframe(1d, end)
        });

        var pose = GestureEvaluator.Evaluate(definition, 0.5d, 1d);

        Assert.Equal(new[] { rootTransformName, endpointTransformName }.OrderBy(x => x),
            pose.LocalTransforms.Keys.OrderBy(x => x));
        Assert.Equal(new Vector3(1f, 0f, 0f), pose.LocalTransforms[rootTransformName].Position);
        Assert.Equal(new Vector3(0f, 2f, 0f), pose.LocalTransforms[endpointTransformName].Position);
    }

    [Fact]
    public void NegativeElapsedTimeEvaluatesTheStartPose()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), -5d, 1d);

        Assert.Equal(0d, pose.NormalizedProgress);
        Assert.False(pose.IsComplete);
        Assert.Equal(Vector3.Zero, pose.LocalTransforms["root"].Position);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void RejectsNonFiniteElapsedTime(double elapsedSeconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GestureEvaluator.Evaluate(CreateGesture(), elapsedSeconds, 1d));
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void RejectsNonPositiveOrNonFiniteDuration(double durationSeconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GestureEvaluator.Evaluate(CreateGesture(), 0.5d, durationSeconds));
    }

    [Fact]
    public void CompletionIsReportedOnlyWhenEvaluatedProgressReachesOne()
    {
        var beforeEnd = GestureEvaluator.Evaluate(CreateGesture(), 0.999d, 1d);
        var atEnd = GestureEvaluator.Evaluate(CreateGesture(), 1d, 1d);
        var afterEnd = GestureEvaluator.Evaluate(CreateGesture(), 2d, 1d);

        Assert.False(beforeEnd.IsComplete);
        Assert.Equal(0.999d, beforeEnd.NormalizedProgress, 6);
        Assert.True(atEnd.IsComplete);
        Assert.Equal(1d, atEnd.NormalizedProgress);
        Assert.True(afterEnd.IsComplete);
        Assert.Equal(1d, afterEnd.NormalizedProgress);
        Assert.Equal(atEnd.LocalTransforms["root"], afterEnd.LocalTransforms["root"]);
    }

    [Theory]
    [InlineData(0.3d, 3f)]
    [InlineData(0.65d, 6.5f)]
    public void SelectsTheCorrectSegmentAcrossNonUniformKeyframeIntervals(double elapsedSeconds, float expectedX)
    {
        var definition = new GestureDefinition("test.nonuniform-intervals", new[]
        {
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(Vector3.Zero, Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(0.3d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(3f, 0f, 0f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        });

        var pose = GestureEvaluator.Evaluate(definition, elapsedSeconds, 1d);

        Assert.Equal(elapsedSeconds, pose.NormalizedProgress, 12);
        Assert.Equal(expectedX, pose.LocalTransforms["root"].Position.X, 5);
    }

    [Fact]
    public void EvaluatesCallerSuppliedVariationSamplesWithinDeclaredBounds()
    {
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.1d, MaximumLateralOffset = 0.25f };
        var sample = new GestureVariationSample(0.99d, 0.75d);

        var first = GestureEvaluator.EvaluateWithSample(CreateGesture(), 0.5d, 1d, sample, variation);
        var second = GestureEvaluator.EvaluateWithSample(CreateGesture(), 0.5d, 1d, sample, variation);

        Assert.Equal(0.549d, first.NormalizedProgress, 12);
        Assert.Equal(0.125f, first.RootOffset.X, 6);
        Assert.Equal(first.NormalizedProgress, second.NormalizedProgress);
        Assert.Equal(first.RootOffset, second.RootOffset);
        Assert.InRange(first.RootOffset.X, -variation.MaximumLateralOffset, variation.MaximumLateralOffset);
    }

    [Theory]
    [InlineData(-0.01d, 0.5d)]
    [InlineData(1d, 0.5d)]
    [InlineData(double.NaN, 0.5d)]
    [InlineData(0.5d, double.PositiveInfinity)]
    public void RejectsInvalidCallerSuppliedVariationSamples(double speedUnit, double lateralUnit)
    {
        var sample = new GestureVariationSample(speedUnit, lateralUnit);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GestureEvaluator.EvaluateWithSample(CreateGesture(), 0.5d, 1d, sample));
    }

    [Fact]
    public void CallerSuppliedSamplesKeepAgentResultsStableWhenEvaluationOrderChanges()
    {
        var definition = CreateGesture();
        var variation = new GestureVariation
        {
            MaximumSpeedDeviation = 0.1d,
            MaximumLateralOffset = 0.25f
        };

        // These samples stand in for values supplied by a host's stateless keyed source.
        // Their association with stable agent IDs is fixed before either evaluation pass.
        var samplesByAgent = new Dictionary<int, GestureVariationSample>
        {
            [101] = new(0.12d, 0.31d),
            [205] = new(0.73d, 0.84d),
            [309] = new(0.48d, 0.06d),
            [412] = new(0.91d, 0.57d)
        };

        var forward = samplesByAgent.ToDictionary(
            pair => pair.Key,
            pair => GestureEvaluator.EvaluateWithSample(
                definition, 0.375d, 1d, pair.Value, variation));

        var reverse = samplesByAgent.Reverse().ToDictionary(
            pair => pair.Key,
            pair => GestureEvaluator.EvaluateWithSample(
                definition, 0.375d, 1d, pair.Value, variation));

        Assert.Equal(samplesByAgent.Keys.OrderBy(id => id), forward.Keys.OrderBy(id => id));
        foreach (var agentId in samplesByAgent.Keys)
        {
            Assert.Equal(forward[agentId].NormalizedProgress, reverse[agentId].NormalizedProgress);
            Assert.Equal(forward[agentId].RootOffset, reverse[agentId].RootOffset);
            Assert.Equal(forward[agentId].LocalTransforms["root"], reverse[agentId].LocalTransforms["root"]);
        }
    }

    [Fact]
    public void PiecewiseLinearTranslationHasDistinctOneSidedSegmentVelocitiesAtKeyframe()
    {
        var definition = new GestureDefinition("test.translation-discontinuity", new[]
        {
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(Vector3.Zero, Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(0.3d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(6f, 0f, 0f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["root"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        });

        var beforeA = GestureEvaluator.Evaluate(definition, 0.1d, 1d).LocalTransforms["root"].Position.X;
        var beforeB = GestureEvaluator.Evaluate(definition, 0.2d, 1d).LocalTransforms["root"].Position.X;
        var afterA = GestureEvaluator.Evaluate(definition, 0.4d, 1d).LocalTransforms["root"].Position.X;
        var afterB = GestureEvaluator.Evaluate(definition, 0.5d, 1d).LocalTransforms["root"].Position.X;

        var incomingSegmentVelocity = (beforeB - beforeA) / 0.1f;
        var outgoingSegmentVelocity = (afterB - afterA) / 0.1f;

        Assert.Equal(20f, incomingSegmentVelocity, 4);
        Assert.Equal(4f / 0.7f, outgoingSegmentVelocity, 4);
        Assert.NotEqual(incomingSegmentVelocity, outgoingSegmentVelocity);
        // The evaluator supplies poses only: the velocity jump is a boundary fact,
        // not a finite classical acceleration or a derivative API.
    }

    [Fact]
    public void EvaluatorPreservesLeftOnlyAndRightOnlyTransformsAcrossKeyframes()
    {
        var definition = new GestureDefinition("test.asymmetric-transform-union", new[]
        {
            new GestureKeyframe(0d, new Dictionary<string, PoseTransform>
            {
                ["shared"] = new PoseTransform(new Vector3(0f, 0f, 0f), Quaternion.Identity, Vector3.One),
                ["left-only"] = new PoseTransform(new Vector3(2f, 0f, 0f), Quaternion.Identity, Vector3.One)
            }),
            new GestureKeyframe(1d, new Dictionary<string, PoseTransform>
            {
                ["shared"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One),
                ["right-only"] = new PoseTransform(new Vector3(8f, 0f, 0f), Quaternion.Identity, Vector3.One)
            })
        });

        var pose = GestureEvaluator.Evaluate(definition, 0.5d, 1d);

        Assert.Equal(new[] { "left-only", "right-only", "shared" }, pose.LocalTransforms.Keys.OrderBy(name => name));
        Assert.Equal(2f, pose.LocalTransforms["left-only"].Position.X);
        Assert.Equal(8f, pose.LocalTransforms["right-only"].Position.X);
        Assert.Equal(5f, pose.LocalTransforms["shared"].Position.X);
    }

    [Fact]
    public void EvaluatedPoseTransformMapCannotBeMutatedThroughDictionaryInterface()
    {
        var pose = GestureEvaluator.Evaluate(CreateGesture(), 0.5d, 1d);
        var transforms = Assert.IsAssignableFrom<IDictionary<string, PoseTransform>>(pose.LocalTransforms);

        Assert.Throws<NotSupportedException>(() =>
            transforms.Add("injected", PoseTransform.Identity));
        Assert.DoesNotContain("injected", pose.LocalTransforms.Keys);
    }

    private static GestureDefinition CreateGesture()
    {
        var start = new Dictionary<string, PoseTransform>
        {
            ["root"] = new PoseTransform(Vector3.Zero, Quaternion.Identity, Vector3.One)
        };
        var end = new Dictionary<string, PoseTransform>
        {
            ["root"] = new PoseTransform(new Vector3(10f, 0f, 0f), Quaternion.Identity, Vector3.One)
        };
        return new GestureDefinition("test.translate", new[]
        {
            new GestureKeyframe(0, start),
            new GestureKeyframe(1, end)
        });
    }
}
