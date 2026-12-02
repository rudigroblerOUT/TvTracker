namespace TvTracker.UI.Models;

/// <param name="ShowId">Null for a show outside the catalog.</param>
public record NextRole(Guid? ShowId, string ExternalId, string Title, string? PosterUrl, int? Year, ShowStatus Status, string? Character,
    double Popularity, double? Rating);
