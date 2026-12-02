namespace TvTracker.UI.Models;

/// <param name="Before">The average rating of the episodes before it; After, of it and the next nine.</param>
public record GetsGoodTurn(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, string Title, int EpisodesBefore, int MinutesBefore,
    double Before, double After);
