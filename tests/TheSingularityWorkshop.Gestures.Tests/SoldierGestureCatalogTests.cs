using System.Linq;
using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class SoldierGestureCatalogTests
{
    [Fact]
    public void CatalogExposesAdvanceMarchHaltAndSaluteProcedures()
    {
        Assert.Equal("soldier.tactical-advance", SoldierGestureCatalog.TacticalAdvance.Id);
        Assert.Equal("soldier.march", SoldierGestureCatalog.March.Id);
        Assert.Equal("soldier.controlled-halt", SoldierGestureCatalog.ControlledHalt.Id);
        Assert.Equal("soldier.salute", SoldierGestureCatalog.Salute.Id);
    }

    [Fact]
    public void TacticalAdvanceRetainsProviderDefinedWeaponAnchors()
    {
        var gesture = SoldierGestureCatalog.TacticalAdvance;
        Assert.Equal("left_hand", gesture.Anchors.Single(anchor => anchor.Name == "weapon-support").ParentJoint);
        Assert.Equal("right_hand", gesture.Anchors.Single(anchor => anchor.Name == "weapon-control").ParentJoint);
    }

    [Fact]
    public void MarchContainsAlternatingFootAndReciprocalArmPhases()
    {
        var march = SoldierGestureCatalog.March;
        var leftLead = GestureEvaluator.Evaluate(march, .25d, 1d);
        var rightLead = GestureEvaluator.Evaluate(march, .5d, 1d);

        Assert.True(leftLead.LocalTransforms["left_foot"].Position.Y >
                    leftLead.LocalTransforms["right_foot"].Position.Y);
        Assert.True(rightLead.LocalTransforms["right_foot"].Position.Y >
                    rightLead.LocalTransforms["left_foot"].Position.Y);
        Assert.True(leftLead.LocalTransforms["left_hand"].Position.Y >
                    leftLead.LocalTransforms["right_hand"].Position.Y);
        Assert.True(rightLead.LocalTransforms["right_hand"].Position.Y >
                    rightLead.LocalTransforms["left_hand"].Position.Y);
    }

    [Fact]
    public void ControlledHaltEndsWithFeetTogetherAndNoAdditionalRootTravel()
    {
        var halt = SoldierGestureCatalog.ControlledHalt;
        var final = GestureEvaluator.Evaluate(halt, 1d, 1d);
        var before = GestureEvaluator.Evaluate(halt, .5d, 1d);

        Assert.Equal(before.LocalTransforms["root"].Position, final.LocalTransforms["root"].Position);
        Assert.Equal(final.LocalTransforms["left_foot"].Position.Z, final.LocalTransforms["right_foot"].Position.Z);
    }

    [Fact]
    public void SaluteMovesOnlyTheRightHandAndReturnsToItsInitialPose()
    {
        var salute = SoldierGestureCatalog.Salute;
        var start = GestureEvaluator.Evaluate(salute, 0d, 1d);
        var peak = GestureEvaluator.Evaluate(salute, .5d, 1d);
        var end = GestureEvaluator.Evaluate(salute, 1d, 1d);

        Assert.True(peak.LocalTransforms["right_hand"].Position.Y > start.LocalTransforms["right_hand"].Position.Y);
        Assert.Equal(start.LocalTransforms["left_hand"], peak.LocalTransforms["left_hand"]);
        Assert.Equal(start.LocalTransforms["right_hand"], end.LocalTransforms["right_hand"]);
    }

    [Fact]
    public void SameIdentityGetsStableIndividualizedMarchMotion()
    {
        var variation = new GestureVariation
        {
            MaximumSpeedDeviation = .06d,
            MaximumLocalTranslationAmplitudeDeviation = .1f
        };
        var first = GestureEvaluator.Evaluate(SoldierGestureCatalog.March, .37d, 1d, variation, 1001UL);
        var replay = GestureEvaluator.Evaluate(SoldierGestureCatalog.March, .37d, 1d, variation, 1001UL);
        var other = GestureEvaluator.Evaluate(SoldierGestureCatalog.March, .37d, 1d, variation, 1002UL);

        Assert.Equal(first.LocalTransforms, replay.LocalTransforms);
        Assert.NotEqual(first.LocalTransforms["left_foot"].Position, other.LocalTransforms["left_foot"].Position);
    }
}
