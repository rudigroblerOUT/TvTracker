namespace TvTracker.UI.Models;

/// <summary>
/// How a season that just ended did (3 to 45 days after its finale); spoiler-free.
/// </summary>
/// <param name="Verdict">One of <see cref="TvTracker.IntegrationEvents.SeasonVerdicts"/>.</param>
/// <param name="Finale">One of <see cref="TvTracker.IntegrationEvents.FinaleVerdicts"/>; null without a finale rating.</param>
/// <param name="Started">Our users who watched any of it; null under 5. Finished: of those, who watched the finale.</param>
public record SeasonVerdict(int Number, DateTime FinaleAiredAtUtc, double Rating, string Verdict, double? OthersMedian, string? Finale,
    int? Started, int? Finished);
