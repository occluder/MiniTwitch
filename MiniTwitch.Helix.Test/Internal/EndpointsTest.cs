using MiniTwitch.Helix.Internal.Models;

namespace MiniTwitch.Helix.Test.Internal;

public class EndpointsTest
{
    [Fact]
    public void UpdateChannelGuestStarSettings_UsesPatch()
    {
        Assert.Equal(HttpMethod.Patch, Endpoints.UpdateChannelGuestStarSettings.Method);
    }

    [Fact]
    public void CustomPowerUpEndpoints_UseExpectedMethods()
    {
        Assert.Equal(HttpMethod.Post, Endpoints.CreateCustomPowerUp.Method);
        Assert.Equal(HttpMethod.Patch, Endpoints.UpdateCustomPowerUp.Method);
        Assert.Equal(HttpMethod.Delete, Endpoints.DeleteCustomPowerUp.Method);
    }
}
