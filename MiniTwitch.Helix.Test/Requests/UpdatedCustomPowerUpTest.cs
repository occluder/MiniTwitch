using System.Text.Json;
using MiniTwitch.Helix.Internal;
using MiniTwitch.Helix.Requests;

namespace MiniTwitch.Helix.Test.Requests;

public class UpdatedCustomPowerUpTest
{
    static readonly JsonSerializerOptions _options = HelixApiClient.SerializerOptions;

    [Fact]
    public void OmitsUnsetFields()
    {
        var body = new UpdatedCustomPowerUp(isPaused: true);

        string json = JsonSerializer.Serialize(body, _options);

        Assert.Equal("""{"is_paused":true}""", json);
    }

    [Fact]
    public void SerializesLimitSettings()
    {
        var body = new UpdatedCustomPowerUp(
            bits: 500,
            isMaxPerStreamEnabled: false,
            maxPerStream: 10,
            isGlobalCooldownEnabled: true,
            globalCooldownSeconds: 30
        );

        string json = JsonSerializer.Serialize(body, _options);

        Assert.Equal(
            """{"bits":500,"is_max_per_stream_enabled":false,"max_per_stream":10,"is_global_cooldown_enabled":true,"global_cooldown_seconds":30}""",
            json
        );
    }
}
