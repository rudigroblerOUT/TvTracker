namespace TvTracker.InsightsEngine;

/// <summary>
/// Everything Analytics knows about one show, computed hourly and served as-is by Analytics.API.
/// Our users' averages appear only once at least <see cref="InsightRules.MinRatingsToShow"/> ratings back them.
/// </summary>
/// <param name="Trend">"rising", "falling" or "steady" across seasons; null with fewer than three rated seasons.</param>
/// <param name="Histograms">Rating distributions; null in documents computed before they were added.</param>
/// <param name="Viewing">Our users' viewing; null below the minimum number of viewers.</param>
/// <param name="Momentum">Our users' follows; null below the minimum number of followers.</param>
/// <param name="Patterns">How the show's episode ratings behave, from the provider's ratings; null before they were added.</param>
/// <param name="Tags">Short labels for how the show is released and watched (see <see cref="ShowTags"/>); null before they were added.</param>
/// <param name="Dna">The show's DNA; null before it was added.</param>
/// <param name="Outlook">Forecasts for a running show; null for ended shows and before they were added.</param>
public record ShowInsights(
    Guid ShowId,
    string Title,
    DateTime ComputedAtUtc,
    RatingPair Rating,
    IReadOnlyList<SeasonStats> Seasons,
    SeasonHighlight? BestSeason,
    SeasonHighlight? WorstSeason,
    string? Trend,
    IReadOnlyList<TopEpisode> TopEpisodes,
    RunFacts Run,
    Premiere? NextPremiere,
    IReadOnlyList<SharedCast> SharedCast,
    Histograms? Histograms = null,
    Viewing? Viewing = null,
    Momentum? Momentum = null,
    EpisodePatterns? Patterns = null,
    IReadOnlyList<ShowTag>? Tags = null,
    ShowDna? Dna = null,
    Outlook? Outlook = null,
    GetsGood? GetsGood = null,
    Landing? Landing = null,
    SeasonVerdict? SeasonVerdict = null,
    WorthIt? WorthIt = null);
