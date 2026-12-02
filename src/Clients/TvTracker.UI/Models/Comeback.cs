namespace TvTracker.UI.Models;

/// <summary>
/// "Is it worth going back?" for a dropped show (see Analytics.API's ComebackApi).
/// </summary>
/// <param name="Verdict">"gets-good", "better", "same", "worse" or "unknown".</param>
public record Comeback(Guid ShowId, string Title, string? PosterUrl, int Watched, int Aired, DateTime LastWatchedAtUtc,
    ComebackEpisode StoppedAt, string Verdict, double? BeforeYouStopped, double? Ahead, int AheadEpisodes, int AheadMinutes,
    ComebackFrom? BetterFrom, ComebackTurn? GetsGoodAt, double? YourAverage);
