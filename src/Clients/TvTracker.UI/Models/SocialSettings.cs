namespace TvTracker.UI.Models;

/// <summary>
/// Leave either out (null) to keep it as it is.
/// </summary>
public record SocialSettings(bool? ShareActivity, bool? Private = null);
