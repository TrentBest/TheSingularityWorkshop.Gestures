using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

/// <summary>
/// A rig-independent sample soldier procedure. The named transforms are an example
/// contract only; consumers map them to their own rig and own locomotion/physics.
/// </summary>
public sealed class SoldierMovementGestureTests
{
    [Fact]
    public void TacticalAdvanceHasStableRigIndependentTransformNames()
    {
        var gesture = CreateTacticalAdvance();

        Assert.Equal("soldier.tactical-advance", gesture.Id);
        Assert.Equal(3, gesture.Keyframes.Count);
        Assert.Contains("root", gesture.Keyframes[0].LocalTransforms.Keys);
        Assert.Contains("left_foot", gesture.Keyframes[1].LocalTransforms.Keys);
        Assert.Contains("right_foot", gesture.Keyframes[1].LocalTransforms.Keys);
        Assert.Contains("left_hand", gesture.Keyframes[2].LocalTransforms.Keys);
        Assert.Contains("right_hand", gesture.Keyframes[2].LocalTransforms.Keys);
    }

    [Fact]
    public void TacticalAdvanceEvaluatesDeterministicallyAtTheSameProgress()
    {
        var gesture = CreateTacticalAdvance();

        var first = GestureEvaluator.Evaluate(gesture, 0.5, 1.0);
        var second = GestureEvaluator.Evaluate(gesture, 0.5, 1.0);

        Assert.Equal(first.NormalizedProgress, second.NormalizedProgress);
        Assert.Equal(first.LocalTransforms["root"], second.LocalTransforms["root"]);
        Assert.Equal(first.LocalTransforms["left_foot"], second.LocalTransforms["left_foot"]);
    }

    [Fact]
    public void AnchorsRemainProviderDefinedRatherThanAssumingAUniversalRig()
    {
        var gesture = CreateTacticalAdvance();

        Assert.Contains(gesture.Anchors, anchor => anchor.Name == "weapon-support");
        Assert.Equal("left_hand", gesture.Anchors.Single(anchor => anchor.Name == "weapon-support").ParentJoint);
    }

    [Fact]
    public void TacticalAdvanceCohortIsIdentityStableAndTightensOnlyAtCompletedStepBoundaries()
    {
        var gesture = CreateTacticalAdvance();
        var progression = new MarchingCohesionProgression(
            new GestureVariation { MaximumSpeedDeviation = 0.2d, MaximumLateralOffset = 0.4f },
            new GestureVariation { MaximumSpeedDeviation = 0.025d, MaximumLateralOffset = 0.05f },
            0.5d);
        var samples = new Dictionary<string, GestureVariationSample>(StringComparer.Ordinal)
        {
            ["soldier-alpha"] = new(0.2d, 0.8d),
            ["soldier-bravo"] = new(0.65d, 0.35d),
            ["soldier-charlie"] = new(0.9d, 0.1d),
            ["soldier-delta"] = new(0.4d, 0.7d)
        };
        var states = samples.Keys.ToDictionary(
            identity => identity,
            _ => progression.Start(),
            StringComparer.Ordinal);

        // Enumeration order is deliberately changed; samples and state remain attached to stable IDs.
        var forward = EvaluateCohort(samples.Keys, gesture, samples, states);
        var reverse = EvaluateCohort(samples.Keys.Reverse(), gesture, samples, states);

        foreach (var identity in samples.Keys)
        {
            AssertPoseEqual(forward[identity], reverse[identity]);
            Assert.Equal(6, forward[identity].LocalTransforms.Count);
            Assert.Equal(
                new[] { "left_foot", "left_hand", "pelvis", "right_foot", "right_hand", "root" },
                forward[identity].LocalTransforms.Keys.OrderBy(name => name, StringComparer.Ordinal));
        }

        var expectedSpeedDeviation = new[] { 0.2d, 0.1d, 0.05d, 0.025d };
        var expectedLateralOffset = new[] { 0.4f, 0.2f, 0.1f, 0.05f };
        for (var completedStep = 1; completedStep <= 6; completedStep++)
        {
            foreach (var identity in samples.Keys)
                states[identity] = states[identity].CompleteMarchStep();

            var variationIndex = completedStep / 2;
            foreach (var identity in samples.Keys)
            {
                var state = states[identity];
                Assert.Equal(completedStep, state.CompletedMarchSteps);
                Assert.Equal(expectedSpeedDeviation[variationIndex], state.CurrentVariation.MaximumSpeedDeviation, 12);
                Assert.Equal(expectedLateralOffset[variationIndex], state.CurrentVariation.MaximumLateralOffset, 6);

                var sample = samples[identity];
                var earlyPartial = state.Evaluate(gesture, 0.25d, 1d, sample);
                var latePartial = state.Evaluate(gesture, 0.75d, 1d, sample);
                Assert.Equal(earlyPartial.RootOffset, latePartial.RootOffset);
                Assert.Equal(6, earlyPartial.LocalTransforms.Count);
                Assert.Equal(
                    new[] { "left_foot", "left_hand", "pelvis", "right_foot", "right_hand", "root" },
                    earlyPartial.LocalTransforms.Keys.OrderBy(name => name, StringComparer.Ordinal));
            }
        }

        // This verifies only deterministic requested local pose output and presentation offset.
        // It does not claim locomotion, foot contact, slot occupancy, collision clearance, or world movement.
        Assert.Equal(0, progression.Start().CompletedMarchSteps);
    }

    private static Dictionary<string, EvaluatedPose> EvaluateCohort(
        IEnumerable<string> identities,
        GestureDefinition gesture,
        IReadOnlyDictionary<string, GestureVariationSample> samples,
        IReadOnlyDictionary<string, MarchingCohesionState> states)
    {
        var results = new Dictionary<string, EvaluatedPose>(StringComparer.Ordinal);
        foreach (var identity in identities)
            results.Add(identity, states[identity].Evaluate(gesture, 0.4d, 1d, samples[identity]));
        return results;
    }

    private static void AssertPoseEqual(EvaluatedPose expected, EvaluatedPose actual)
    {
        Assert.Equal(expected.NormalizedProgress, actual.NormalizedProgress);
        Assert.Equal(expected.IsComplete, actual.IsComplete);
        Assert.Equal(expected.RootOffset, actual.RootOffset);
        Assert.Equal(expected.LocalTransforms.Keys.OrderBy(name => name, StringComparer.Ordinal),
            actual.LocalTransforms.Keys.OrderBy(name => name, StringComparer.Ordinal));
        foreach (var name in expected.LocalTransforms.Keys)
            Assert.Equal(expected.LocalTransforms[name], actual.LocalTransforms[name]);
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
