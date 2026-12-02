namespace TvTracker.InsightsEngine;

public static class InsightRules
{
    /// <summary>
    /// Our users' averages are hidden until this many ratings back them, so no one's rating can be singled out.
    /// </summary>
    public const int MinRatingsToShow = 5;

    /// <summary>
    /// Viewing and follow figures need this many users behind them, for the same reason.
    /// </summary>
    public const int MinUsersToShow = 5;

    /// <summary>
    /// A viewer counts as having stopped after this many days without watching the show.
    /// </summary>
    public const int StoppedAfterDays = 30;

    /// <summary>
    /// Episode-rating spreads (standard deviation) below this are "steady", from <see cref="RollercoasterSpread"/>
    /// a "rollercoaster", "varied" between. On TVmaze, most shows fall between 0.25 and 0.6 (median about 0.4).
    /// </summary>
    public const double SteadySpread = 0.3;

    public const double RollercoasterSpread = 0.6;

    /// <summary>
    /// Consistency needs this many rated episodes.
    /// </summary>
    public const int MinRatedEpisodesForConsistency = 20;

    /// <summary>
    /// A season counts as a decline from the peak when it's at least this far below it (0-10 scale).
    /// </summary>
    public const double DeclineMargin = 0.3;

    /// <summary>
    /// A show that gets good this many minutes in (or later) has a slow start worth warning about, in the backlog, time
    /// off and the worth-it score alike.
    /// </summary>
    public const int SlowStartMinutes = 180;
}
