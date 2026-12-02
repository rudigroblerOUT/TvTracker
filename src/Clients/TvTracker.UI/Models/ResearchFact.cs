namespace TvTracker.UI.Models;

/// <param name="CatalogField">Set when saving this fact overrides the catalog's (TVmaze's) value.</param>
public record ResearchFact(string Key, string Label, string Kind, string? CatalogField, string? Saved, string? Catalog, IReadOnlyList<ResearchFactOption> Options);
