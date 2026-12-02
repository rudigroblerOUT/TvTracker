namespace TvTracker.UI.Models;

/// <param name="ShowId">Set when the show is in the catalog.</param>
public record NamedCharacter(string Character, Guid PersonId, string Actor, Guid? ShowId, string Title, string? PosterUrl, int? Year);
