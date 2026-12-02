namespace TvTracker.UI.Models;

public record YearEpisode(Guid ShowId, string ShowTitle, string? PosterUrl, int SeasonNumber, int EpisodeNumber, string Title, double Rating);
