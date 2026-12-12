using System.Text.Json;
using MiniTwitch.Helix.Internal;
using MiniTwitch.Helix.Responses;

namespace MiniTwitch.Helix.Test.Responses;

public class UserSubscriptionTest
{
    static readonly JsonSerializerOptions _options = HelixApiClient.SerializerOptions;

    [Fact]
    public void ReadsFreeTrial()
    {
        string json = """
            {
              "data": [
                {
                  "broadcaster_id": "149747285",
                  "broadcaster_name": "TwitchPresents",
                  "broadcaster_login": "twitchpresents",
                  "is_free_trial": true,
                  "is_gift": false,
                  "tier": "1000"
                }
              ]
            }
            """;

        var response = JsonSerializer.Deserialize<UserSubscription>(json, _options);

        Assert.NotNull(response);
        var subscription = Assert.Single(response.Data);
        Assert.True(subscription.IsFreeTrial);
        Assert.False(subscription.IsGift);
    }
}
