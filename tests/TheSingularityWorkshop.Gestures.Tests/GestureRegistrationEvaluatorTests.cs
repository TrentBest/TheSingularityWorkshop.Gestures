using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureRegistrationEvaluatorTests
{
    [Fact]
    public void CompatibleActorRegistersAgainstProviderProfileAndConcreteTarget()
    {
        var profile = CreateProfile();
        var result = GestureRegistrationEvaluator.Evaluate(
            profile, "squad-actor-01", "barracks-instance-7",
            ["root", "left-hand", "right-hand"], ["left-hand", "right-hand"]);

        Assert.True(result.IsCompatible);
        Assert.Equal("squad-actor-01", result.ActorInstanceId);
        Assert.Equal("barracks-instance-7", result.TargetInstanceId);
        Assert.Equal("barracks.registration", result.Profile.RegistrationGestureId);
        Assert.Empty(result.MissingAnchorNames);
        Assert.Empty(result.MissingEffectorIds);
    }

    [Fact]
    public void ReportsMissingAnchorsAndEffectorsSeparatelyAndDeterministically()
    {
        var result = GestureRegistrationEvaluator.Evaluate(
            CreateProfile(), "actor-2", "tank-crew-station-3",
            ["root"], ["left-hand"]);

        Assert.False(result.IsCompatible);
        Assert.Equal(new[] { "left-hand", "right-hand" }, result.MissingAnchorNames);
        Assert.Equal(new[] { "right-hand" }, result.MissingEffectorIds);
    }

    [Fact]
    public void RegistrationPoseIsASeparateReferenceFromActionOffers()
    {
        var profile = CreateProfile();
        Assert.Equal("tank.crew.register", profile.RegistrationGestureId);
        Assert.DoesNotContain(profile.RegistrationGestureId, profile.RequiredAnchorNames);
    }

    [Fact]
    public void RejectsInvalidProfileAndInstanceIdentity()
    {
        Assert.Throws<ArgumentException>(() =>
            new GestureRegistrationProfile("", "offer", "1", "tank", "tank.register"));
        Assert.Throws<ArgumentException>(() =>
            new GestureRegistrationProfile("provider", "offer", "1", "tank", "tank.register",
                requiredAnchorNames: ["hatch", "hatch"]));

        var profile = CreateProfile();
        Assert.Throws<ArgumentException>(() =>
            GestureRegistrationEvaluator.Evaluate(profile, "", "tank-1", [], []));
        Assert.Throws<ArgumentException>(() =>
            GestureRegistrationEvaluator.Evaluate(profile, "actor-1", "tank-1", [" "], []));
    }

    private static GestureRegistrationProfile CreateProfile() => new(
        "rawwar.tank", "crew-station", "2", "tank-crew-station",
        "tank.crew.register",
        ["left-hand", "right-hand"],
        ["left-hand", "right-hand"]);
}
