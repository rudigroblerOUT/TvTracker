namespace TvTracker.UI.Models;

/// <param name="Home">Cast members born in the country the shows are set in.</param>
public record SettingCountry(string Country, int Shows, int Cast, int Home, IReadOnlyList<BirthplaceCount> BornIn);
