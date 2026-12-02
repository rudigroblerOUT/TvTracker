namespace TvTracker.UI.Models;

/// <summary>
/// Episode duels for one show: the next pair to compare and the user's ranking so far.
/// </summary>
public record DuelState(int Watched, int Duels, DuelPair? Pair, IReadOnlyList<DuelRank> Ranking);
