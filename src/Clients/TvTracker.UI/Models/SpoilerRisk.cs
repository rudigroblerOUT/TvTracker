namespace TvTracker.UI.Models;

/// <param name="Level">"high", "medium" or "low".</param>
/// <param name="CalmsAround">When the risk should fall to low, if nothing more airs.</param>
public record SpoilerRisk(Guid ShowId, string Title, string? PosterUrl, string Level, double Score, int Unseen, SpoilerEpisode Latest,
    int Behind, int BehindMinutes, DateTimeOffset? CalmsAround, bool Started);
