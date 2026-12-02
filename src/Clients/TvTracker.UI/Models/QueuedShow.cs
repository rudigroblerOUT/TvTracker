namespace TvTracker.UI.Models;

/// <param name="Rank">Its place among the catalog's most popular.</param>
/// <param name="Started">Gathered or drafted, not saved.</param>
/// <param name="Prepared">The research assistant gathered and drafted for it.</param>
public record QueuedShow(Guid ShowId, string Title, string? PosterUrl, int Rank, string? Network, int? Year, bool Started, bool Prepared = false);
