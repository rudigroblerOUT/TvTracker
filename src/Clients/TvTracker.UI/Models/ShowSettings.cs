namespace TvTracker.UI.Models;

/// <summary>
/// Where a show is set and filmed, from Wikidata.
/// </summary>
/// <param name="StandsIn">Filming places far from anywhere it's set, each with the setting it plays.</param>
public record ShowSettings(Guid ShowId, IReadOnlyList<AtlasPlace> Places, IReadOnlyList<AtlasPlace> Filmed, IReadOnlyList<StandIn> StandsIn);
