namespace TvTracker.UI.Models;

public record TimeMachineEpisode(Guid ShowId, string ShowTitle, string? PosterUrl, Guid EpisodeId, int SeasonNumber, int EpisodeNumber,
    string Title, DateTimeOffset AiredAtUtc, double? Rating, bool Watched);
