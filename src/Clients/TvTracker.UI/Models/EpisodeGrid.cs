namespace TvTracker.UI.Models;

/// <summary>
/// Every regular episode's rating by season, with the best and weakest episodes and the best run.
/// </summary>
public record EpisodeGrid(Guid ShowId, IReadOnlyList<GridSeason> Seasons, GridCell? Best, GridCell? Weakest, GridRun? BestRun);
