namespace TvTracker.InsightsEngine;

/// <summary>
/// How a season that just finished did, for a few weeks after its finale: its rating against the show's other seasons,
/// its finale against the season, and how many of our viewers who started it have finished it. Spoiler-free: no titles.
/// </summary>
/// <param name="Number">The season.</param>
/// <param name="FinaleAiredAtUtc">When its last episode aired.</param>
/// <param name="Rating">The provider's average for its rated episodes.</param>
/// <param name="Verdict">One of <see cref="TvTracker.IntegrationEvents.SeasonVerdicts"/>.</param>
/// <param name="OthersMedian">The median of the other seasons that count; null when none does.</param>
/// <param name="SeasonsCompared">Other seasons that count (3+ rated episodes).</param>
/// <param name="SeasonsHigher">Of those, rated above this one; ties are in neither count.</param>
/// <param name="SeasonsLower">Of those, rated below it.</param>
/// <param name="FinaleRating">The finale's provider rating; null when it has none.</param>
/// <param name="Finale">One of <see cref="TvTracker.IntegrationEvents.FinaleVerdicts"/>; null without a finale rating.</param>
/// <param name="Started">Our users who watched any of its episodes; null under <see cref="InsightRules.MinUsersToShow"/>.</param>
/// <param name="Finished">Of those, who have watched its finale; null when <paramref name="Started"/> is.</param>
/// <param name="ReadyAtUtc">When the season could first be called over: 3 days after the finale, or later for a running
/// show that had to be quiet for a while first.</param>
public record SeasonVerdict(int Number, int Episodes, DateTime FinaleAiredAtUtc, double Rating, int RatedEpisodes, string Verdict,
    double? OthersMedian, int SeasonsCompared, int SeasonsHigher, int SeasonsLower, double? FinaleRating, string? Finale,
    int? Started, int? Finished, DateTime ReadyAtUtc)
{
    /// <summary>
    /// A verdict is given from this long after the finale…
    /// </summary>
    public static readonly TimeSpan From = TimeSpan.FromDays(3);

    /// <summary>
    /// …until this long after it; readers of stored documents check it too, in case the pipeline stalls.
    /// </summary>
    public static readonly TimeSpan Until = TimeSpan.FromDays(45);
}
