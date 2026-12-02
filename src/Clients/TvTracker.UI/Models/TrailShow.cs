namespace TvTracker.UI.Models;

/// <param name="ShowId">Null for a show outside the catalog.</param>
public record TrailShow(Guid? ShowId, string? ExternalId, string Title, string? PosterUrl, int? Year, ShowStatus Status,
    string Character, bool Voice, double? Rating, DateTimeOffset? FirstAiredUtc, DateTimeOffset? LastAiredUtc, int? Episodes);
