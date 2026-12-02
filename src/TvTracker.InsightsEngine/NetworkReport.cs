namespace TvTracker.InsightsEngine;

/// <summary>
/// A network's (or streaming service's) report card, from the provider's data on its catalog shows: how they're rated,
/// how its ended shows end, how often a season is followed by another, and how long the waits between seasons are.
/// </summary>
/// <param name="Network">The network's name, or <see cref="NetworkReports.Catalog"/> for every show (the baseline).</param>
/// <param name="Shows">Its catalog shows.</param>
/// <param name="Ended">Of those, ended.</param>
/// <param name="AverageRating">The provider's average rating of its rated shows.</param>
/// <param name="Endings">How its ended shows land; null with fewer than <see cref="NetworkReports.MinJudged"/> judged.</param>
/// <param name="Renewals">How often its seasons come back; null with fewer than <see cref="NetworkReports.MinJudged"/> decided.</param>
/// <param name="MedianWaitDays">The median days from a season's last episode to the next's first; null with fewer than
/// <see cref="NetworkReports.MinJudged"/> waits.</param>
/// <param name="DropsAtOnce">The share of its shows whose latest season dropped at once (streaming-style).</param>
/// <param name="Best">Its best rated shows.</param>
/// <param name="GreatEndings">Its shows that stick the landing (or end on a great finale), best finale first.</param>
public record NetworkReport(string Network, DateTime ComputedAtUtc, int Shows, int Ended, double? AverageRating,
    NetworkEndings? Endings, NetworkRenewals? Renewals, int? MedianWaitDays, int Waits, double DropsAtOnce,
    IReadOnlyList<NetworkShow> Best, IReadOnlyList<NetworkShow> GreatEndings);
