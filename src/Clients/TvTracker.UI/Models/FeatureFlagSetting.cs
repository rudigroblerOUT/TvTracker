namespace TvTracker.UI.Models;

/// <summary>
/// A feature flag on the flags page (see Identity.API's FlagsApi).
/// </summary>
/// <param name="Default">What flagd.json says.</param>
/// <param name="Targeting">flagd.json treats some users differently; an override applies to everyone.</param>
/// <param name="Override">Set on the flags page; null when flagd.json decides.</param>
/// <param name="Plans">The plans the feature is part of; null for every plan.</param>
/// <param name="Name">The feature's short name.</param>
public record FeatureFlagSetting(string Key, string? Description, bool Default, bool Targeting, bool? Override, bool On,
    IReadOnlyList<string>? Plans = null, string? Name = null);
