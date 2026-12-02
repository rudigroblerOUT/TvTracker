namespace TvTracker.UI.Models;

// Catalog

/// <param name="TitleCount">For a search by term: how many of the results match by title (they come first); the rest
/// are similar in meaning. Null when there's no such split.</param>
public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount, int? TitleCount = null);
