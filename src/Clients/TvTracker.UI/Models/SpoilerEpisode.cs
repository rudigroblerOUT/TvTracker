namespace TvTracker.UI.Models;

/// <param name="Kind">"finale", "premiere" or "episode".</param>
public record SpoilerEpisode(int SeasonNumber, int EpisodeNumber, DateTimeOffset AiredAtUtc, string Kind);
