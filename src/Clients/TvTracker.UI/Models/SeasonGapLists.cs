namespace TvTracker.UI.Models;

public record SeasonGapLists(IReadOnlyList<GapShow> Longest, IReadOnlyList<GapShow> Revived, IReadOnlyList<GapShow> WaitingNow);
