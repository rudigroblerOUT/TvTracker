namespace TvTracker.UI.Models;

/// <param name="Source">"settings", "configuration" or "test-network".</param>
/// <param name="Test">A stand-in that goes through the test network.</param>
public record AffiliateProgramInfo(string Name, IReadOnlyList<string> Services, IReadOnlyList<string> Regions, string Currency, bool Valid,
    string Source = "configuration", bool Test = false);
