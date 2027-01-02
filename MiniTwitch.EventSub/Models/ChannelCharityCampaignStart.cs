using System.Text.Json.Serialization;
using MiniTwitch.EventSub.Internal;

namespace MiniTwitch.EventSub.Models;

/// <summary>
/// A notification when the broadcaster starts a charity campaign
/// </summary>
[EventSubEvent("channel.charity_campaign.start", "1")]
public partial struct ChannelCharityCampaignStart
{
    /// <summary>An ID that identifies the charity campaign</summary>
    public partial string Id { get; }
    /// <summary>An ID that identifies the broadcaster running the campaign</summary>
    [JsonPropertyName("broadcaster_user_id")]
    public partial long BroadcasterId { get; }
    /// <summary>The broadcaster's login name</summary>
    [JsonPropertyName("broadcaster_user_login"), Intern]
    public partial string BroadcasterUsername { get; }
    /// <summary>The broadcaster's display name</summary>
    [JsonPropertyName("broadcaster_user_name"), Intern]
    public partial string BroadcasterDisplayName { get; }
    /// <summary>The charity's name</summary>
    [Intern]
    public partial string CharityName { get; }
    /// <summary>A description of the charity</summary>
    public partial string CharityDescription { get; }
    /// <summary>A URL to an image of the charity's logo</summary>
    public partial string CharityLogo { get; }
    /// <summary>A URL to the charity's website</summary>
    public partial string CharityWebsite { get; }
    /// <summary>An object that contains the current amount of donations that the campaign has received</summary>
    public partial CampaignAmount CurrentAmount { get; }
    /// <summary>An object that contains the campaign's target fundraising goal</summary>
    public partial CampaignAmount TargetAmount { get; }
    /// <summary>The UTC timestamp of when the broadcaster started the campaign</summary>
    public partial DateTimeOffset StartedAt { get; }

}
