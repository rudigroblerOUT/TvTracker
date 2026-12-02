namespace TvTracker.UI.Models;

/// <param name="Current">Episodes in a row, up to the latest aired, each watched within a week of airing.</param>
public record KeptUp(Guid ShowId, string Title, string? PosterUrl, int Current, int Longest, int Season, int Episode);
