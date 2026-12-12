using System.Text.Json;
using MiniTwitch.Helix.Internal;
using MiniTwitch.Helix.Requests;

namespace MiniTwitch.Helix.Test.Requests;

public class NewCustomPowerUpTest
{
    static readonly JsonSerializerOptions _options = HelixApiClient.SerializerOptions;

    [Fact]
    public void SerializesRequiredFields()
    {
        var body = new NewCustomPowerUp("Alert the Horde", 100);

        string json = JsonSerializer.Serialize(body, _options);

        Assert.Equal("""{"title":"Alert the Horde","bits":100}""", json);
    }

    [Fact]
    public void SerializesOptionalFields()
    {
        var body = new NewCustomPowerUp(
            "Alert the Horde",
            100,
            prompt: "Enter a message",
            isEnabled: true,
            backgroundColor: "#9147FF",
            isUserInputRequired: false,
            isMaxPerStreamEnabled: true,
            maxPerStream: 5,
            isMaxPerUserPerStreamEnabled: true,
            maxPerUserPerStream: 2,
            isGlobalCooldownEnabled: true,
            globalCooldownSeconds: 60
        );

        string json = JsonSerializer.Serialize(body, _options);

        Assert.Equal(
            """{"title":"Alert the Horde","bits":100,"prompt":"Enter a message","is_enabled":true,"background_color":"#9147FF","is_user_input_required":false,"is_max_per_stream_enabled":true,"max_per_stream":5,"is_max_per_user_per_stream_enabled":true,"max_per_user_per_stream":2,"is_global_cooldown_enabled":true,"global_cooldown_seconds":60}""",
            json
        );
    }
}
