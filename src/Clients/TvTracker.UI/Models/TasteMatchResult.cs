namespace TvTracker.UI.Models;

/// <summary>
/// A Taste Match's result (see the engine's TasteMatch): how well two people's TV tastes match and what may be said of it.
/// </summary>
public record TasteMatchResult(int Score, string Line, IReadOnlyList<MatchShow> BothLove, IReadOnlyList<string> BothInto, MatchDifference? Differ,
    IReadOnlyList<MatchPick> WatchTogether, bool Loose);
