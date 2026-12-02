namespace TvTracker.UI.Models;

/// <param name="Crossover">The crossover event it's part of ("Infection"), when the shows' titles say so.</param>
public record WatchOrderEpisode(Guid Id, Guid ShowId, int SeasonNumber, int EpisodeNumber, string Title, DateTimeOffset AirsAtUtc,
    int? RuntimeMinutes, string? Crossover);
