namespace TvTracker.UI.Models;

/// <summary>
/// The TV atlas: where a set of shows is set.
/// </summary>
/// <param name="Yours">From the user's shows, not the popular fallback.</param>
/// <param name="Placed">Of <paramref name="Shows"/>, how many have a setting on the map.</param>
/// <param name="Kind">"set" or "filmed": which the places are.</param>
/// <param name="StandIns">Filming places that play somewhere else, most shows first.</param>
public record Atlas(bool Yours, string Kind, int Shows, int Placed, IReadOnlyList<AtlasPlace> Places, IReadOnlyList<AtlasCountry> Countries,
    IReadOnlyList<StandInCity> StandIns);
