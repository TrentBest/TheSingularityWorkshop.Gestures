using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureActionSynchronizationEvaluatorTests
{
    [Fact]
    public void Accepts_two_independent_affordances_in_one_frame_and_skew_window()
    {
        var procedure = CreateProcedure(maximumSkew: 20);
        var result = GestureActionSynchronizationEvaluator.Evaluate(
            procedure, "both-hands", Definitions(), Observations(leftTimestamp: 100, rightTimestamp: 115), 200);

        Assert.Equal(GestureActionSynchronizationStatus.Accepted, result.Status);
        Assert.Equal("two-hand-panel", result.ProcedureId);
        Assert.Equal("1", result.ProcedureVersion);
        Assert.Equal("both-hands", result.GroupId);
        Assert.Equal("player", result.CoordinateFrame);
        Assert.Equal(100L, result.MinimumObservationTimestampNanoseconds);
        Assert.Equal(115L, result.MaximumObservationTimestampNanoseconds);
        Assert.Equal(new[] { SpatialAffordanceStatus.Accepted, SpatialAffordanceStatus.Accepted },
            result.Phases.Select(phase => phase.Status));
    }

    [Fact]
    public void Preserves_each_effector_status_when_one_is_outside_its_target()
    {
        var procedure = CreateProcedure(maximumSkew: 20);
        var observations = Observations(100, 105);
        observations["right"] = Observe("right-hand", 105, new Vector3(2, 0, 0));

        var result = GestureActionSynchronizationEvaluator.Evaluate(
            procedure, "both-hands", Definitions(), observations, 200);

        Assert.Equal(GestureActionSynchronizationStatus.Rejected, result.Status);
        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Phases[0].Status);
        Assert.Equal(SpatialAffordanceStatus.OutsideTarget, result.Phases[1].Status);
    }

    [Fact]
    public void Rejects_observations_outside_the_declared_synchronization_window()
    {
        var result = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(maximumSkew: 10), "both-hands", Definitions(),
            Observations(100, 111), 200);

        Assert.Equal(GestureActionSynchronizationStatus.Rejected, result.Status);
        Assert.Equal(11L, result.MaximumObservationTimestampNanoseconds - result.MinimumObservationTimestampNanoseconds);
    }

    [Theory]
    [InlineData(GestureTrackingState.Lost)]
    [InlineData(GestureTrackingState.NotTracked)]
    public void Tracking_loss_interrupts_the_group_and_preserves_other_effector_acceptance(
        GestureTrackingState trackingState)
    {
        var observations = Observations(100, 105);
        observations["right"] = Observe("right-hand", 105, Vector3.Zero, trackingState);

        var result = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(20), "both-hands", Definitions(), observations, 200);

        Assert.Equal(GestureActionSynchronizationStatus.Interrupted, result.Status);
        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Phases[0].Status);
        Assert.Equal(SpatialAffordanceStatus.TrackingUnavailable, result.Phases[1].Status);
    }

    [Fact]
    public void Stale_or_mismatched_frame_observations_interrupt_the_group()
    {
        var stale = Observations(10, 105);
        var staleResult = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(200), "both-hands", Definitions(), stale, 200);
        Assert.Equal(GestureActionSynchronizationStatus.Interrupted, staleResult.Status);
        Assert.Equal(SpatialAffordanceStatus.ObservationStale, staleResult.Phases[0].Status);

        var wrongFrame = Observations(100, 105);
        wrongFrame["right"] = new GestureSpatialObservation(
            "right-hand", 105, "world", Vector3.Zero, 0.95, GestureTrackingState.Tracked);
        var frameResult = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(20), "both-hands", Definitions(), wrongFrame, 200);
        Assert.Equal(GestureActionSynchronizationStatus.Interrupted, frameResult.Status);
        Assert.Equal(SpatialAffordanceStatus.CoordinateFrameMismatch, frameResult.Phases[1].Status);
    }

    [Fact]
    public void Missing_observation_is_reported_as_tracking_interruption()
    {
        var observations = Observations(100, 105);
        observations.Remove("right");

        var result = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(20), "both-hands", Definitions(), observations, 200);

        Assert.Equal(GestureActionSynchronizationStatus.Interrupted, result.Status);
        Assert.Equal(SpatialAffordanceStatus.TrackingUnavailable, result.Phases[1].Status);
        Assert.Null(result.Phases[1].ObservationTimestampNanoseconds);
    }

    [Fact]
    public void Different_definition_frames_interrupt_even_when_each_effector_is_individually_accepted()
    {
        var definitions = Definitions();
        definitions["right"] = CreateDefinition("right-hand", "world");
        var observations = Observations(100, 105);
        observations["right"] = new GestureSpatialObservation(
            "right-hand", 105, "world", Vector3.Zero, 0.95, GestureTrackingState.Tracked);

        var result = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(20), "both-hands", definitions, observations, 200);

        Assert.Equal(GestureActionSynchronizationStatus.Interrupted, result.Status);
        Assert.Null(result.CoordinateFrame);
        Assert.All(result.Phases, phase => Assert.Equal(SpatialAffordanceStatus.Accepted, phase.Status));
    }

    [Fact]
    public void Rejects_an_affordance_bound_to_a_different_effector_than_its_declared_phase()
    {
        var definitions = Definitions();
        definitions["left"] = CreateDefinition("right-hand", "player");

        var result = GestureActionSynchronizationEvaluator.Evaluate(
            CreateProcedure(20), "both-hands", definitions, Observations(100, 105), 200);

        Assert.Equal(GestureActionSynchronizationStatus.Rejected, result.Status);
        Assert.Equal(SpatialAffordanceStatus.EffectorMismatch, result.Phases[0].Status);
        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Phases[1].Status);
    }

    private static GestureActionProcedure CreateProcedure(long maximumSkew) =>
        new("two-hand-panel", "1", [
            new GestureActionPhase("left", 0, "left-hand", "panel.left", 0, 1, "host.left"),
            new GestureActionPhase("right", 1, "right-hand", "panel.right", 0, 1, "host.right")
        ], [new GestureActionSynchronizationGroup("both-hands", ["left", "right"], maximumSkew)]);

    private static Dictionary<string, SpatialAffordanceDefinition> Definitions() => new()
    {
        ["left"] = CreateDefinition("left-hand", "player"),
        ["right"] = CreateDefinition("right-hand", "player")
    };

    private static SpatialAffordanceDefinition CreateDefinition(string effectorId, string frame) =>
        new($"target.{effectorId}", effectorId, frame, SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
            0.05f, 0.7, 0, 1000, 100);

    private static Dictionary<string, GestureSpatialObservation> Observations(long leftTimestamp, long rightTimestamp) => new()
    {
        ["left"] = Observe("left-hand", leftTimestamp, Vector3.Zero),
        ["right"] = Observe("right-hand", rightTimestamp, Vector3.Zero)
    };

    private static GestureSpatialObservation Observe(
        string effectorId, long timestamp, Vector3 position,
        GestureTrackingState state = GestureTrackingState.Tracked) =>
        new(effectorId, timestamp, "player", position, 0.95, state);
}
