namespace TvTracker.UI.Models;

/// <summary>
/// Analytics' loved and known shows, sent on to the catalog for From the makers you love.
/// </summary>
public record LovedShows(IReadOnlyList<LovedShow> Loved, IReadOnlyList<Guid> Known);
