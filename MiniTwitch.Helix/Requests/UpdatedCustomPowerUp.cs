namespace MiniTwitch.Helix.Requests;

public class UpdatedCustomPowerUp
{
    public string? Title { get; }
    public long? Bits { get; }
    public string? Prompt { get; }
    public bool? IsEnabled { get; }
    public string? BackgroundColor { get; }
    public bool? IsUserInputRequired { get; }
    public bool? IsMaxPerStreamEnabled { get; }
    public int? MaxPerStream { get; }
    public bool? IsMaxPerUserPerStreamEnabled { get; }
    public int? MaxPerUserPerStream { get; }
    public bool? IsGlobalCooldownEnabled { get; }
    public int? GlobalCooldownSeconds { get; }
    public bool? IsPaused { get; }

    public UpdatedCustomPowerUp(
        string? title = null,
        long? bits = null,
        string? prompt = null,
        bool? isEnabled = null,
        string? backgroundColor = null,
        bool? isUserInputRequired = null,
        bool? isMaxPerStreamEnabled = null,
        int? maxPerStream = null,
        bool? isMaxPerUserPerStreamEnabled = null,
        int? maxPerUserPerStream = null,
        bool? isGlobalCooldownEnabled = null,
        int? globalCooldownSeconds = null,
        bool? isPaused = null
    )
    {
        this.Title = title;
        this.Bits = bits;
        this.Prompt = prompt;
        this.IsEnabled = isEnabled;
        this.BackgroundColor = backgroundColor;
        this.IsUserInputRequired = isUserInputRequired;
        this.IsMaxPerStreamEnabled = isMaxPerStreamEnabled;
        this.MaxPerStream = maxPerStream;
        this.IsMaxPerUserPerStreamEnabled = isMaxPerUserPerStreamEnabled;
        this.MaxPerUserPerStream = maxPerUserPerStream;
        this.IsGlobalCooldownEnabled = isGlobalCooldownEnabled;
        this.GlobalCooldownSeconds = globalCooldownSeconds;
        this.IsPaused = isPaused;
    }
}
