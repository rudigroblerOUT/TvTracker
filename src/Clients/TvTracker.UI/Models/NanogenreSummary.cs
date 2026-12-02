namespace TvTracker.UI.Models;

/// <param name="Posters">Posters of its most popular shows.</param>
public record NanogenreSummary(string Slug, string Name, int ShowCount, IReadOnlyList<string> Posters);
