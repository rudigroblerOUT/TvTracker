namespace TvTracker.UI.Models;

/// <param name="ShowId">Set when the show is in the catalog; otherwise search finds (and imports) it.</param>
public record ReunionShow(string ExternalId, Guid? ShowId, string Title, string? PosterUrl, ShowStatus Status, DateOnly? Premiered, double? Rating);
