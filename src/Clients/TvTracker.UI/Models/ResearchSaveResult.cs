namespace TvTracker.UI.Models;

public record ResearchSaveResult(SavedResearch Saved, IReadOnlyList<ResearchCatalogOutcome> Catalog);
