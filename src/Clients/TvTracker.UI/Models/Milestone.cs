namespace TvTracker.UI.Models;

/// <param name="Number">Its place among the show's regular episodes, by the catalog's count.</param>
public record Milestone(Guid ShowId, string Title, string? PosterUrl, int Number, int Season, int Episode, DateTimeOffset AirsAtUtc, bool Story);
