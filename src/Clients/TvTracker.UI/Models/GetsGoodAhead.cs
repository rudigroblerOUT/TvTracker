namespace TvTracker.UI.Models;

/// <param name="EpisodesAway">Episodes between the user's furthest one and it.</param>
public record GetsGoodAhead(int SeasonNumber, int EpisodeNumber, string Title, int EpisodesAway, int MinutesAway);
