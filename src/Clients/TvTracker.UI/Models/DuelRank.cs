namespace TvTracker.UI.Models;

/// <param name="Score">0-100: the chance it beats an average episode of the show, by the user's answers.</param>
public record DuelRank(Guid EpisodeId, int Score, int Wins, int Losses);
