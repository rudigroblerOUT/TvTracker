namespace TvTracker.UI.Models;

/// <param name="ShowId">Null for a show known only from an actor's credits.</param>
public record DegreesShow(Guid? ShowId, string Title, string? PosterUrl, int? Year);
