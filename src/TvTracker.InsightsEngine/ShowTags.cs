namespace TvTracker.InsightsEngine;

/// <summary>
/// The tags Analytics gives shows, and the rules behind them.
/// </summary>
public static class ShowTags
{
    /// <summary>
    /// Most recent full season released on a single day, or in up to <see cref="MaxDropDays"/> batches (a streaming-style drop).
    /// Weekly releases aren't tagged: nearly every show is weekly.
    /// </summary>
    public const string DropsAtOnce = "drops-at-once";

    /// <summary>
    /// Short seasons (at most <see cref="BingeableMaxEpisodesPerSeason"/> episodes on average), at most
    /// <see cref="BingeableMaxMinutes"/> in all, with nothing left to air.
    /// </summary>
    public const string Bingeable = "bingeable";

    /// <summary>
    /// Everything aired fits in <see cref="WeekendBingeMaxMinutes"/>, with nothing left to air.
    /// </summary>
    public const string WeekendBinge = "weekend-binge";

    /// <summary>
    /// Our users average at least <see cref="FanFavoriteMinStars"/> (from the minimum number of ratings), or the provider rates it at least <see cref="FanFavoriteMinExternal"/>.
    /// </summary>
    public const string FanFavorite = "fan-favorite";

    /// <summary>
    /// One season, and the show has ended.
    /// </summary>
    public const string LimitedSeries = "limited-series";

    /// <summary>
    /// Typical episode at most <see cref="QuickEpisodeMaxMinutes"/> minutes.
    /// </summary>
    public const string QuickEpisodes = "quick-episodes";

    /// <summary>
    /// At least <see cref="LongRunningMinSeasons"/> seasons.
    /// </summary>
    public const string LongRunning = "long-running";

    /// <summary>
    /// Made by someone credited behind the camera on at least <see cref="ProlificMinShows"/> shows on the catalog
    /// provider (Dick Wolf, Chuck Lorre). Labelled "Prolific creator" when they created this show, else "Prolific producer".
    /// </summary>
    public const string ProlificCreator = "prolific-creator";

    public const int MaxDropDays = 3;
    public const int BingeableMaxEpisodesPerSeason = 10;
    public const int BingeableMaxMinutes = 50 * 60;
    public const int WeekendBingeMaxMinutes = 12 * 60;
    public const double FanFavoriteMinStars = 4.3;
    public const double FanFavoriteMinExternal = 8.5;
    public const int QuickEpisodeMaxMinutes = 30;
    public const int LongRunningMinSeasons = 10;

    /// <summary>
    /// Same threshold as the catalog's "prolific" on show and person pages.
    /// </summary>
    public const int ProlificMinShows = 10;
}
