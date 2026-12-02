namespace TvTracker.UI.Models;

/// <param name="StandsAlone">A comedy, animated, reality or game show, whose episodes usually work out of order.</param>
public record HolidayEpisode(Guid ShowId, string ShowTitle, string? PosterUrl, Guid EpisodeId, int SeasonNumber, int EpisodeNumber,
    string Title, DateTimeOffset? AirsAtUtc, int? RuntimeMinutes, double? Rating, bool InTitle, bool StandsAlone);
