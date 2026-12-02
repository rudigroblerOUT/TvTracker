namespace TvTracker.UI.Models;

/// <param name="Outcome">"applied" or "removed".</param>
public record ResearchCatalogOutcome(string Key, string Field, string Outcome);
