namespace TvTracker.UI.Models;

/// <summary>
/// From the makers: a show someone created or developed (in the catalog or not).
/// </summary>
public record MadeShow(Guid? ShowId, string ExternalId, string Title, string? PosterUrl, int? From, int? To, ShowStatus Status,
    double? Rating, double Popularity, bool New, string? Kind = null);
