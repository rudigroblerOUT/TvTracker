namespace TvTracker.InsightsEngine;

/// <summary>
/// Whether an ended show sticks the landing, from the provider's ratings of its finale (its last aired episode) and
/// final season against the rest. Spoiler-free: no titles. Null for shows still running, without enough ratings, or
/// whose final season has too few rated episodes to check.
/// </summary>
/// <param name="Verdict">One of <see cref="LandingVerdicts"/>.</param>
/// <param name="FinaleRating">The finale's provider rating.</param>
/// <param name="ShowMedian">The median rating of its episodes.</param>
/// <param name="FinaleBeats">
/// <paramref name="RatedLower"/> / <paramref name="OtherEpisodes"/>, rounded. Kept for documents stored before the counts
/// existed, which the UI reads it from until they're recomputed; new readers should use the counts.
/// </param>
/// <param name="FinalSeasonRank">Where the final season ranks among its rated seasons (1 = best); null with fewer than three.</param>
/// <param name="RankedSeasons">How many seasons were ranked; 0 when the final season wasn't.</param>
/// <param name="RatedHigher">Other episodes rated above the finale; ties are in neither count.</param>
/// <param name="RatedLower">Other episodes rated below the finale.</param>
/// <param name="OtherEpisodes">Its other rated episodes.</param>
/// <param name="SeasonsCompared">The other seasons the final season was compared with (those with 3+ rated episodes).</param>
/// <param name="SeasonsHigher">Of those, how many rate higher; <paramref name="SeasonsLower"/> lower; ties in neither.</param>
public record Landing(string Verdict, double FinaleRating, double ShowMedian, double FinaleBeats,
    int? FinalSeasonRank, int RankedSeasons, int RatedHigher = 0, int RatedLower = 0, int OtherEpisodes = 0,
    int SeasonsCompared = 0, int SeasonsHigher = 0, int SeasonsLower = 0);
