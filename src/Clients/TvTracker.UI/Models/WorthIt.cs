namespace TvTracker.UI.Models;

/// <summary>
/// Is it worth the time? Analytics' 0-100 score, from the provider's rating and the factors that move it.
/// </summary>
/// <param name="Verdict">"worth-it", "mostly", "mixed" or "hard-to-recommend".</param>
/// <param name="Value">The rating plus every factor's points, on the rating's scale.</param>
/// <param name="StillRunning">The ending isn't in the score yet.</param>
public record WorthIt(int Score, string Verdict, double Rating, double Value, IReadOnlyList<WorthItFactor> Factors, int RuntimeMinutes,
    bool StillRunning);
