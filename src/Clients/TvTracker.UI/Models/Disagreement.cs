namespace TvTracker.UI.Models;

/// <param name="Field">"network", "premiered" or "episodes".</param>
public record Disagreement(string Field, string? Catalog, string Wikidata);
