namespace TvTracker.InsightsEngine;

/// <summary>
/// Is it worth your time? The provider's rating, moved by what decides whether the hours pay off: a slow start, a
/// decline and the share of the show it covers, the ending, and how even the episodes are. On the rating's scale
/// (<paramref name="Value"/>), then 0-100 between fixed anchors (<see cref="WorthItScale"/>). Every part is a <see cref="WorthItFactor"/> the UI shows, so the score is never a black box.
/// </summary>
/// <param name="Score">0-100: <see cref="WorthItScale.ZeroAt"/> on the rating's scale is 0, <see cref="WorthItScale.FullAt"/> 100.</param>
/// <param name="Verdict">One of <see cref="WorthItVerdicts"/>.</param>
/// <param name="Rating">The provider's rating the score starts from.</param>
/// <param name="Value">The rating plus every factor's points.</param>
/// <param name="RuntimeMinutes">What it takes: the aired regular episodes' running time.</param>
/// <param name="StillRunning">The ending isn't in the score yet.</param>
public record WorthIt(int Score, string Verdict, double Rating, double Value, IReadOnlyList<WorthItFactor> Factors,
    int RuntimeMinutes, bool StillRunning);
