using System.Numerics;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class SpatialAffordanceEvaluatorTests
{
    [Fact]
    public void Sphere_accepts_position_inside_radius_and_tolerance()
    {
        var definition = CreateDefinition(
            target: SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
            toleranceMeters: 0.05f);
        var observation = Observe(new Vector3(0.299f, 0f, 0f));

        var result = SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds: 250);

        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Status);
        Assert.True(result.IsAccepted);
    }

    [Fact]
    public void Sphere_rejects_position_outside_radius_and_tolerance()
    {
        var definition = CreateDefinition(
            target: SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
            toleranceMeters: 0.05f);
        var observation = Observe(new Vector3(0.301f, 0f, 0f));

        var result = SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds: 250);

        Assert.Equal(SpatialAffordanceStatus.OutsideTarget, result.Status);
        Assert.False(result.IsAccepted);
    }

    [Fact]
    public void Axis_aligned_box_includes_its_exact_boundary()
    {
        var definition = CreateDefinition(
            target: SpatialTargetRegion.AxisAlignedBox(Vector3.Zero, new Vector3(0.5f)),
            toleranceMeters: 0f);
        var observation = Observe(new Vector3(0.5f, -0.5f, 0.5f));

        var result = SpatialAffordanceEvaluator.Evaluate(definition, observation, evaluatedAtNanoseconds: 250);

        Assert.Equal(SpatialAffordanceStatus.Accepted, result.Status);
    }

    [Fact]
    public void Coordinate_frame_and_effector_mismatches_fail_closed()
    {
        var definition = CreateDefinition();

        var wrongFrame = Observe(Vector3.Zero, coordinateFrame: "world");
        var wrongEffector = Observe(Vector3.Zero, effectorId: "left-hand");

        Assert.Equal(
            SpatialAffordanceStatus.CoordinateFrameMismatch,
            SpatialAffordanceEvaluator.Evaluate(definition, wrongFrame, 250).Status);
        Assert.Equal(
            SpatialAffordanceStatus.EffectorMismatch,
            SpatialAffordanceEvaluator.Evaluate(definition, wrongEffector, 250).Status);
    }

    [Fact]
    public void Tracking_loss_and_low_confidence_fail_closed()
    {
        var definition = CreateDefinition();
        var lost = Observe(Vector3.Zero, trackingState: GestureTrackingState.Lost);
        var uncertain = Observe(Vector3.Zero, trackingConfidence: 0.69);

        Assert.Equal(
            SpatialAffordanceStatus.TrackingUnavailable,
            SpatialAffordanceEvaluator.Evaluate(definition, lost, 250).Status);
        Assert.Equal(
            SpatialAffordanceStatus.TrackingConfidenceTooLow,
            SpatialAffordanceEvaluator.Evaluate(definition, uncertain, 250).Status);
    }

    [Fact]
    public void Stale_future_not_yet_available_and_expired_observations_are_distinct()
    {
        var definition = CreateDefinition(maximumObservationAgeNanoseconds: 20);
        var fresh = Observe(Vector3.Zero, timestampNanoseconds: 250);
        var stale = Observe(Vector3.Zero, timestampNanoseconds: 100);
        var future = Observe(Vector3.Zero, timestampNanoseconds: 251);

        Assert.Equal(SpatialAffordanceStatus.ObservationStale,
            SpatialAffordanceEvaluator.Evaluate(definition, stale, 250).Status);
        Assert.Equal(SpatialAffordanceStatus.ObservationFromFuture,
            SpatialAffordanceEvaluator.Evaluate(definition, future, 250).Status);
        Assert.Equal(SpatialAffordanceStatus.NotYetAvailable,
            SpatialAffordanceEvaluator.Evaluate(
                CreateDefinition(availableFromNanoseconds: 300),
                fresh,
                250).Status);
        Assert.Equal(SpatialAffordanceStatus.Expired,
            SpatialAffordanceEvaluator.Evaluate(
                CreateDefinition(expiresAtNanoseconds: 250),
                fresh,
                250).Status);
    }

    [Fact]
    public void Same_inputs_produce_the_same_evaluation_result()
    {
        var definition = CreateDefinition();
        var observation = Observe(new Vector3(0.1f, 0.1f, 0f));

        var first = SpatialAffordanceEvaluator.Evaluate(definition, observation, 250);
        var second = SpatialAffordanceEvaluator.Evaluate(definition, observation, 250);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Invalid_observation_and_target_values_are_rejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new GestureSpatialObservation(
                "right-hand", 1, "player", new Vector3(float.NaN, 0f, 0f), 1d, GestureTrackingState.Tracked));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SpatialTargetRegion.Sphere(Vector3.Zero, 0f));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SpatialTargetRegion.AxisAlignedBox(Vector3.Zero, new Vector3(0.5f, 0f, 0.5f)));
    }

    private static SpatialAffordanceDefinition CreateDefinition(
        SpatialTargetRegion? target = null,
        float toleranceMeters = 0.05f,
        long availableFromNanoseconds = 100,
        long expiresAtNanoseconds = 1000,
        long maximumObservationAgeNanoseconds = 100) =>
        new(
            id: "target.right-hand.panel",
            effectorId: "right-hand",
            coordinateFrame: "player",
            target: target ?? SpatialTargetRegion.Sphere(Vector3.Zero, 0.25f),
            toleranceMeters: toleranceMeters,
            minimumTrackingConfidence: 0.7d,
            availableFromNanoseconds: availableFromNanoseconds,
            expiresAtNanoseconds: expiresAtNanoseconds,
            maximumObservationAgeNanoseconds: maximumObservationAgeNanoseconds);

    private static GestureSpatialObservation Observe(
        Vector3 position,
        string effectorId = "right-hand",
        string coordinateFrame = "player",
        long timestampNanoseconds = 200,
        double trackingConfidence = 0.95d,
        GestureTrackingState trackingState = GestureTrackingState.Tracked) =>
        new(effectorId, timestampNanoseconds, coordinateFrame, position, trackingConfidence, trackingState);
}
