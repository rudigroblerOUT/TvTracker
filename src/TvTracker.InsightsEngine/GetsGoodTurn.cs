namespace TvTracker.InsightsEngine;

/// <param name="EpisodesBefore">Aired regular episodes before it.</param>
/// <param name="MinutesBefore">Their runtime: how long it takes to get there.</param>
/// <param name="Before">The average rating of the rated episodes before it.</param>
/// <param name="After">The average rating of it and the next nine rated episodes.</param>
public record GetsGoodTurn(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, string Title, int EpisodesBefore, int MinutesBefore,
    double Before, double After);
