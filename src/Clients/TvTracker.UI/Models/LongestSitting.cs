namespace TvTracker.UI.Models;

public record LongestSitting(DateOnly Date, int Episodes, int Minutes, Guid ShowId, string Title, string? PosterUrl, int Shows);
