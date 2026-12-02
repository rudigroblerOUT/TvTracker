namespace TvTracker.InsightsEngine;

/// <summary>
/// The fixed anchors of <see cref="WorthIt.Score"/>. Over the 595 shows scored when it was added, the median score was
/// 50, 13 shows reached 100, and the verdicts split 13% worth it, 40% mostly, 28% mixed and 18% hard to recommend. Fixed rather than percentiles, so a show's score only moves when the show does.
/// </summary>
public static class WorthItScale
{
    public const double ZeroAt = 6.0;
    public const double FullAt = 9.0;

    public static int Score(double value) => (int)Math.Round(100 * Math.Clamp((value - ZeroAt) / (FullAt - ZeroAt), 0, 1));

    public static string Verdict(int score) => score switch
    {
        >= 75 => WorthItVerdicts.WorthIt,
        >= 50 => WorthItVerdicts.Mostly,
        >= 30 => WorthItVerdicts.Mixed,
        _ => WorthItVerdicts.HardToRecommend
    };
}
