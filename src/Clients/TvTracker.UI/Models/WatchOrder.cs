namespace TvTracker.UI.Models;

/// <summary>
/// A universe's episodes in air order, across its shows (see Catalog.API's UniverseApi).
/// </summary>
public record WatchOrder(Guid Id, string Name, IReadOnlyList<ShowSummary> Shows, IReadOnlyList<WatchOrderEpisode> Episodes, int Undated);
