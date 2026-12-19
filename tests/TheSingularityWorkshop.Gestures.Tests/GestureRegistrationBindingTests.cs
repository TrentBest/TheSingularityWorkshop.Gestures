using TheSingularityWorkshop.Gestures;
using Xunit;

namespace TheSingularityWorkshop.Gestures.Tests;

public sealed class GestureRegistrationBindingTests
{
    [Fact]
    public void BindsMatchingDiscoveredOfferAndRegistrationProfile()
    {
        var result = GestureRegistrationBinding.Evaluate(Target(), Registration());

        Assert.True(result.IsBound);
        Assert.Equal(GestureRegistrationBindingStatus.Bound, result.Status);
    }

    [Theory]
    [InlineData("other-provider", "crew-station", "2", "tank-crew-station", "tank.crew.register", GestureRegistrationBindingStatus.ProviderMismatch)]
    [InlineData("rawwar.tank", "other-offer", "2", "tank-crew-station", "tank.crew.register", GestureRegistrationBindingStatus.OfferMismatch)]
    [InlineData("rawwar.tank", "crew-station", "1", "tank-crew-station", "tank.crew.register", GestureRegistrationBindingStatus.StaleVersion)]
    [InlineData("rawwar.tank", "crew-station", "2", "vehicle", "tank.crew.register", GestureRegistrationBindingStatus.TargetKindMismatch)]
    [InlineData("rawwar.tank", "crew-station", "2", "tank-crew-station", "tank.crew.attach", GestureRegistrationBindingStatus.RegistrationGestureNotAdvertised)]
    public void ReportsExactBindingFailure(
        string providerId, string offerId, string version, string targetKind,
        string gestureId, GestureRegistrationBindingStatus expected)
    {
        var profile = new GestureRegistrationProfile(
            providerId, offerId, version, targetKind, gestureId,
            ["left-hand", "right-hand"], ["left-hand", "right-hand"]);

        var result = GestureRegistrationBinding.Evaluate(Target(), profile);

        Assert.Equal(expected, result.Status);
        Assert.False(result.IsBound);
    }

    [Fact]
    public void RejectsNullProfiles()
    {
        Assert.Throws<ArgumentNullException>(() =>
            GestureRegistrationBinding.Evaluate(null!, Registration()));
        Assert.Throws<ArgumentNullException>(() =>
            GestureRegistrationBinding.Evaluate(Target(), null!));
    }

    private static GestureTargetProfile Target() => new(
        "rawwar.tank", "crew-station", "2", "tank-crew-station",
        capabilities: ["crewable"], gestureIds: ["tank.crew.register", "tank.crew.load"]);

    private static GestureRegistrationProfile Registration() => new(
        "rawwar.tank", "crew-station", "2", "tank-crew-station",
        "tank.crew.register", ["left-hand", "right-hand"], ["left-hand", "right-hand"]);
}
