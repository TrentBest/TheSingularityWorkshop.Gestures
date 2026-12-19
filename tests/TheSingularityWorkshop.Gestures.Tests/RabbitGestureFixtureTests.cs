using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

/// <summary>Rabbit-specific transform fixture; not a canonical armature or physical gait solver.</summary>
public sealed class RabbitGestureFixtureTests
{
    [Fact]
    public void ListeningKeepsBodySettledAndEarsIndependentlyExpressive()
    {
        var pose = GestureEvaluator.Evaluate(Listening(), 0.5d, 1d);
        Assert.Equal(0f, pose.LocalTransforms["root"].Position.Y);
        Assert.NotEqual(pose.LocalTransforms["left_ear"], pose.LocalTransforms["right_ear"]);
        Assert.Contains("forepaw_left", pose.LocalTransforms.Keys);
        Assert.Contains("hindpaw_right", pose.LocalTransforms.Keys);
    }

    [Fact]
    public void HopExpressesHindlimbLaunchFlightAndForepawFirstLanding()
    {
        var hop = Hop();
        Assert.Equal(5, hop.Keyframes.Count);
        var gather = GestureEvaluator.Evaluate(hop, 0d, 1d);
        var launch = GestureEvaluator.Evaluate(hop, 0.25d, 1d);
        var flight = GestureEvaluator.Evaluate(hop, 0.5d, 1d);
        var landing = GestureEvaluator.Evaluate(hop, 0.75d, 1d);
        var settle = GestureEvaluator.Evaluate(hop, 1d, 1d);

        Assert.True(launch.LocalTransforms["hindlimb_left"].Position.Z <
                    gather.LocalTransforms["hindlimb_left"].Position.Z);
        Assert.True(flight.LocalTransforms["pelvis"].Position.Y >
                    gather.LocalTransforms["pelvis"].Position.Y);
        Assert.True(landing.LocalTransforms["forepaw_left"].Position.Z >
                    landing.LocalTransforms["hindpaw_left"].Position.Z);
        Assert.Contains("forepaw_right", flight.LocalTransforms.Keys);
        Assert.Contains("hindlimb_right", launch.LocalTransforms.Keys);
        Assert.True(settle.LocalTransforms["pelvis"].Position.Y <
                    flight.LocalTransforms["pelvis"].Position.Y);

        foreach (var pose in new[] { gather, launch, flight, landing, settle })
            foreach (var transform in pose.LocalTransforms.Values)
                Assert.InRange(transform.Position.Length(), 0f, 3f);
    }

    [Fact]
    public void HopPoseRemainsContinuousAcrossAuthoredPhaseBoundaries()
    {
        var hop = Hop();
        foreach (var boundary in new[] { 0.25d, 0.5d, 0.75d })
        {
            var before = GestureEvaluator.Evaluate(hop, boundary - 1e-6d, 1d);
            var after = GestureEvaluator.Evaluate(hop, boundary + 1e-6d, 1d);
            foreach (var role in before.LocalTransforms.Keys)
                Assert.InRange(Vector3.Distance(
                    before.LocalTransforms[role].Position,
                    after.LocalTransforms[role].Position), 0f, 0.001f);
        }
    }

    [Fact]
    public void HopReplayIsStableForTheSameRabbitIdentity()
    {
        var gesture = Hop();
        var variation = new GestureVariation { MaximumSpeedDeviation = 0.08d, MaximumLateralOffset = 0.025f };
        var first = GestureEvaluator.Evaluate(gesture, 0.43d, 1d, variation, 0xB01B1EUL);
        var replay = GestureEvaluator.Evaluate(gesture, 0.43d, 1d, variation, 0xB01B1EUL);
        Assert.Equal(first.NormalizedProgress, replay.NormalizedProgress);
        Assert.Equal(first.RootOffset, replay.RootOffset);
        Assert.Equal(first.LocalTransforms, replay.LocalTransforms);
    }

    private static GestureDefinition Listening() => new("rabbit.listen",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.26f,-.12f)), ("head", P(0,.48f,.22f)),
            ("left_ear", P(-.08f,.68f,.18f,-.12f)), ("right_ear", P(.08f,.66f,.16f,.08f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f))),
        Frame(1d, ("root", P(0,0,0)), ("pelvis", P(0,.26f,-.12f)), ("head", P(0,.50f,.24f)),
            ("left_ear", P(-.08f,.76f,.25f,-.34f)), ("right_ear", P(.08f,.72f,.21f,.22f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)),
            ("hindpaw_left", P(-.12f,.02f,-.24f)), ("hindpaw_right", P(.12f,.02f,-.24f)))
    ]);

    private static GestureDefinition Hop() => new("rabbit.hop",
    [
        Frame(0d, ("root", P(0,0,0)), ("pelvis", P(0,.20f,-.18f,.10f)),
            ("hindlimb_left", P(-.12f,.12f,-.18f,.65f)), ("hindlimb_right", P(.12f,.12f,-.18f,.65f)),
            ("hindpaw_left", P(-.12f,.02f,-.22f)), ("hindpaw_right", P(.12f,.02f,-.22f)),
            ("forepaw_left", P(-.12f,.02f,.22f)), ("forepaw_right", P(.12f,.02f,.22f)), ("tail", P(0,.32f,-.38f))),
        Frame(.25d, ("root", P(0,.08f,.04f)), ("pelvis", P(0,.30f,-.30f,-.20f)),
            ("hindlimb_left", P(-.12f,.12f,-.48f,-.75f)), ("hindlimb_right", P(.12f,.12f,-.48f,-.75f)),
            ("hindpaw_left", P(-.12f,.03f,-.56f)), ("hindpaw_right", P(.12f,.03f,-.56f)),
            ("forepaw_left", P(-.12f,.08f,.26f,.45f)), ("forepaw_right", P(.12f,.08f,.26f,.45f)), ("tail", P(0,.42f,-.50f,-.18f))),
        Frame(.5d, ("root", P(0,.34f,.22f)), ("pelvis", P(0,.38f,-.04f,.12f)),
            ("hindlimb_left", P(-.12f,.16f,-.20f,-.30f)), ("hindlimb_right", P(.12f,.16f,-.20f,-.30f)),
            ("hindpaw_left", P(-.12f,.12f,-.28f)), ("hindpaw_right", P(.12f,.12f,-.28f)),
            ("forepaw_left", P(-.12f,.18f,.38f,.25f)), ("forepaw_right", P(.12f,.18f,.38f,.25f)), ("tail", P(0,.48f,-.30f,.10f))),
        Frame(.75d, ("root", P(0,.08f,.48f)), ("pelvis", P(0,.26f,.12f,-.08f)),
            ("hindlimb_left", P(-.12f,.14f,-.02f,.42f)), ("hindlimb_right", P(.12f,.14f,-.02f,.42f)),
            ("hindpaw_left", P(-.12f,.10f,.12f)), ("hindpaw_right", P(.12f,.10f,.12f)),
            ("forepaw_left", P(-.12f,.02f,.62f,.18f)), ("forepaw_right", P(.12f,.02f,.62f,.18f)), ("tail", P(0,.40f,-.12f,.20f))),
        Frame(1d, ("root", P(0,0,.50f)), ("pelvis", P(0,.20f,.34f,.10f)),
            ("hindlimb_left", P(-.12f,.12f,.20f,.60f)), ("hindlimb_right", P(.12f,.12f,.20f,.60f)),
            ("hindpaw_left", P(-.12f,.02f,.18f)), ("hindpaw_right", P(.12f,.02f,.18f)),
            ("forepaw_left", P(-.12f,.02f,.70f)), ("forepaw_right", P(.12f,.02f,.70f)), ("tail", P(0,.32f,.14f)))
    ]);

    private static GestureKeyframe Frame(double t, params (string Name, PoseTransform Pose)[] values) =>
        new(t, values.ToDictionary(v => v.Name, v => v.Pose, StringComparer.Ordinal));

    private static PoseTransform P(float x, float y, float z, float pitch = 0f) =>
        new(new Vector3(x,y,z), Quaternion.CreateFromAxisAngle(Vector3.UnitX, pitch), Vector3.One);
}
