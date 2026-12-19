using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class SoccerGestureCatalogTests
{
    [Fact]
    public void CatalogExposesDistinctPlayerAndBallIntentProcedures()
    {
        Assert.Equal("soccer.pass", SoccerGestureCatalog.Pass.Id);
        Assert.Equal("soccer.shot", SoccerGestureCatalog.Shot.Id);
        Assert.Equal("soccer.kung-fu-kick", SoccerGestureCatalog.KungFuKick.Id);
        Assert.Equal("soccer.face-protection", SoccerGestureCatalog.FaceProtection.Id);
        Assert.Equal("soccer.hands-up-guard", SoccerGestureCatalog.HandsUpGuard.Id);
        Assert.Equal("soccer.throw-in", SoccerGestureCatalog.ThrowIn.Id);
        Assert.Equal("soccer.recoil", SoccerGestureCatalog.Recoil.Id);
        Assert.Equal("soccer.stumble-recovery", SoccerGestureCatalog.StumbleRecovery.Id);
        Assert.Equal("soccer.ball-ground-pass-intent", SoccerGestureCatalog.BallGroundPassIntent.Id);
        Assert.Equal("soccer.ball-lofted-shot-intent", SoccerGestureCatalog.BallLoftedShotIntent.Id);
    }

    [Fact]
    public void GroundPassAndKungFuKickHaveDifferentMovementSignatures()
    {
        var pass = GestureEvaluator.Evaluate(SoccerGestureCatalog.Pass, 0.5d, 1d);
        var martialKick = GestureEvaluator.Evaluate(SoccerGestureCatalog.KungFuKick, 0.5d, 1d);

        Assert.InRange(pass.LocalTransforms["striking_foot"].Position.Y, 0.09f, 0.11f);
        Assert.True(martialKick.LocalTransforms["striking_foot"].Position.Y > 1.8f);
        Assert.NotEqual(
            pass.LocalTransforms["striking_foot"].Rotation,
            martialKick.LocalTransforms["striking_foot"].Rotation);
        Assert.True(martialKick.LocalTransforms["left_hand"].Position.Y > pass.LocalTransforms["left_hand"].Position.Y);
    }

    [Fact]
    public void ShotUsesALargerBackswingThanTheGroundPass()
    {
        var pass = GestureEvaluator.Evaluate(SoccerGestureCatalog.Pass, 0.25d, 1d);
        var shot = GestureEvaluator.Evaluate(SoccerGestureCatalog.Shot, 0.25d, 1d);

        Assert.True(shot.LocalTransforms["striking_foot"].Position.Z <
                    pass.LocalTransforms["striking_foot"].Position.Z);
    }

    [Fact]
    public void FaceProtectionRaisesHandsAndLowersTheHead()
    {
        var initial = GestureEvaluator.Evaluate(SoccerGestureCatalog.FaceProtection, 0d, 1d);
        var response = GestureEvaluator.Evaluate(SoccerGestureCatalog.FaceProtection, 0.5d, 1d);
        var guard = GestureEvaluator.Evaluate(SoccerGestureCatalog.HandsUpGuard, 0.5d, 1d);

        Assert.True(response.LocalTransforms["head"].Position.Y < initial.LocalTransforms["head"].Position.Y);
        Assert.True(response.LocalTransforms["left_hand"].Position.Y > initial.LocalTransforms["left_hand"].Position.Y);
        Assert.True(response.LocalTransforms["right_hand"].Position.Y > initial.LocalTransforms["right_hand"].Position.Y);
        Assert.True(guard.LocalTransforms["left_hand"].Position.Y > 1.8f);
        Assert.True(guard.LocalTransforms["right_hand"].Position.Y > 1.8f);
    }


    [Fact]
    public void ThrowInUsesAnOverheadTwoHandedRelease()
    {
        var setup = GestureEvaluator.Evaluate(SoccerGestureCatalog.ThrowIn, 0.35d, 1d);
        var release = GestureEvaluator.Evaluate(SoccerGestureCatalog.ThrowIn, 0.65d, 1d);

        Assert.True(setup.LocalTransforms["left_hand"].Position.Y > 2f);
        Assert.True(setup.LocalTransforms["right_hand"].Position.Y > 2f);
        Assert.True(release.LocalTransforms["left_hand"].Position.Z >
                    setup.LocalTransforms["left_hand"].Position.Z);
        Assert.True(release.LocalTransforms["right_hand"].Position.Z >
                    setup.LocalTransforms["right_hand"].Position.Z);
    }

    [Fact]
    public void RecoilAndStumbleRecoveryReturnTowardAStableStandingPose()
    {
        var recoil = GestureEvaluator.Evaluate(SoccerGestureCatalog.Recoil, 0.7d, 1d);
        var recoilEnd = GestureEvaluator.Evaluate(SoccerGestureCatalog.Recoil, 1d, 1d);
        var stumble = GestureEvaluator.Evaluate(SoccerGestureCatalog.StumbleRecovery, 0.3d, 1d);
        var recovered = GestureEvaluator.Evaluate(SoccerGestureCatalog.StumbleRecovery, 1d, 1d);

        Assert.True(recoil.LocalTransforms["root"].Position.Z < 0f);
        Assert.True(recoilEnd.LocalTransforms["root"].Position.Z > recoil.LocalTransforms["root"].Position.Z);
        Assert.True(stumble.LocalTransforms["torso"].Position.Z < recovered.LocalTransforms["torso"].Position.Z);
        Assert.Equal(0f, recovered.LocalTransforms["root"].Position.X);
        Assert.Equal(0f, recovered.LocalTransforms["root"].Position.Z);
    }

    [Fact]
    public void BallIntentProceduresDistinguishGroundedAndLoftedTargets()
    {
        var grounded = GestureEvaluator.Evaluate(SoccerGestureCatalog.BallGroundPassIntent, 0.5d, 1d);
        var lofted = GestureEvaluator.Evaluate(SoccerGestureCatalog.BallLoftedShotIntent, 0.5d, 1d);

        Assert.InRange(grounded.LocalTransforms["ball"].Position.Y, 0.10f, 0.12f);
        Assert.True(lofted.LocalTransforms["ball"].Position.Y > 1.8f);
        Assert.True(lofted.LocalTransforms["ball"].Position.Z > grounded.LocalTransforms["ball"].Position.Z);
    }


    [Fact]
    public void KickProceduresExposeNamedContactAnchorsAndTimedContactWindows()
    {
        Assert.Equal("striking_foot",
            SoccerGestureCatalog.Pass.Anchors.Single(anchor => anchor.Name == "ball-contact").ParentJoint);
        Assert.Equal("striking_foot",
            SoccerGestureCatalog.Shot.Anchors.Single(anchor => anchor.Name == "ball-contact").ParentJoint);
        Assert.Equal("striking_foot",
            SoccerGestureCatalog.KungFuKick.Anchors.Single(anchor => anchor.Name == "impact-point").ParentJoint);

        var contact = SoccerGestureCatalog.PassAction.Phases.Single(phase => phase.Id == "contact");
        Assert.Equal("ball-contact", contact.AnchorName);
        Assert.Equal(0.42d, contact.AvailableFromProgression, 6);
        Assert.Equal(0.58d, contact.AvailableThroughProgression, 6);
        Assert.Equal("pass-ball-contact-observed", contact.CompletionEvidenceKey);
    }

    [Fact]
    public void ThrowInActionRequiresSynchronizedTwoHandReleaseEvidence()
    {
        var group = Assert.Single(SoccerGestureCatalog.ThrowInAction.SynchronizationGroups);

        Assert.Equal("two-hand-ball-release", group.Id);
        Assert.Equal(new[] { "left-hand-release", "right-hand-release" }, group.PhaseIds);
        Assert.Equal(50_000_000L, group.MaximumTriggerSkewNanoseconds);
    }

    [Fact]
    public void TraceExposesIndependentTracksForTheWholeBodyProcedure()
    {
        var trace = GestureMotionTraceSampler.Sample(
            SoccerGestureCatalog.KungFuKick,
            durationSeconds: 0.9d,
            sampleCount: 21,
            variation: new GestureVariation
            {
                TrackProfile = new GestureTrackVariationProfile(
                [
                    new GestureTrackVariationRange("striking_foot", -0.015d, 0.015d, 0.96f, 1.04f, 0.98d, 1.02d),
                    new GestureTrackVariationRange("support_foot", -0.005d, 0.005d, 0.99f, 1.01f)
                ])
            },
            identitySeed: 0x51A7UL);

        Assert.Contains("support_foot", trace.TracksByTransform.Keys);
        Assert.Contains("striking_foot", trace.TracksByTransform.Keys);
        Assert.Contains("pelvis", trace.TracksByTransform.Keys);
        Assert.Contains("torso", trace.TracksByTransform.Keys);
        Assert.Contains("left_hand", trace.TracksByTransform.Keys);
        Assert.Contains("right_hand", trace.TracksByTransform.Keys);
        Assert.All(trace.Tracks, track => Assert.NotEmpty(track.Points));
    }
}
