namespace TvTracker.UI.Models;

/// <param name="CaughtUp">False when the user is partway through that show, so the actor may only arrive later.</param>
public record KnownFrom(Guid ShowId, string Title, string? PosterUrl, string? Character, int Watched, int Aired, bool CaughtUp);
