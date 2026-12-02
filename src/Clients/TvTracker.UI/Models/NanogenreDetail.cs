namespace TvTracker.UI.Models;

public record NanogenreDetail(string Slug, string Name, string Source, IReadOnlyList<ShowSummary> Shows);
