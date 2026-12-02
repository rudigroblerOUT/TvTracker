namespace TvTracker.InsightsEngine;

public static partial class NetworkReports
{
    /// <summary>
    /// The baseline row's name: every show in the catalog.
    /// </summary>
    public const string Catalog = "*";

    /// <summary>
    /// A network needs this many catalog shows for a report card.
    /// </summary>
    public const int MinShows = 5;

    /// <summary>
    /// A share (endings, renewals) or the median wait needs this many shows, seasons or waits behind it.
    /// </summary>
    public const int MinJudged = 3;
}
