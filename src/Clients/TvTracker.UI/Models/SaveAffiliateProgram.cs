namespace TvTracker.UI.Models;

/// <summary>
/// A program to save; a null postback key keeps the one it has. <paramref name="New"/> refuses a name already taken.
/// </summary>
public record SaveAffiliateProgram(IReadOnlyList<string> Services, IReadOnlyList<string> Regions, string? Template, string? PostbackKey, string Currency,
    bool Test, bool Enabled, bool New = false);
