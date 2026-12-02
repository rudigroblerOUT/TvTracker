namespace TvTracker.UI.Models;

/// <summary>
/// The waits between a show's seasons.
/// </summary>
/// <param name="TypicalDays">The median wait, given from three waits up.</param>
/// <param name="Now">For a running show: since its last episode, and when it's back if dated.</param>
public record SeasonGaps(Guid ShowId, IReadOnlyList<SeasonGap> Gaps, int? TypicalDays, SeasonGap? Longest, WaitingNow? Now);
