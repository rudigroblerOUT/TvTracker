namespace TvTracker.UI.Models;

/// <summary>
/// An affiliate program as an admin edits it in Settings. The postback key is never sent back.
/// </summary>
/// <param name="Usable">In force: switched on and valid (a test program only where the test network runs).</param>
public record AffiliateProgramSettings(string Name, IReadOnlyList<string> Services, IReadOnlyList<string> Regions, string Template, bool HasPostbackKey,
    string Currency, bool Test, bool Enabled, bool Usable);
