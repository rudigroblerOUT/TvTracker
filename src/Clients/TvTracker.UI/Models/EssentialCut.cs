namespace TvTracker.UI.Models;

/// <summary>
/// A shorter path through a long show (see Analytics.API's EssentialCutApi).
/// </summary>
/// <param name="Noted">Episodes moderators marked essential or skippable, which the cut follows before ratings.</param>
public record EssentialCut(Guid ShowId, string Title, string Level, bool Available, string? Reason, CutTotals Full, CutTotals Cut,
    IReadOnlyList<CutSeason> Seasons, IReadOnlyList<SkipRun> Skips, CutProgress? Progress, int Noted = 0);
