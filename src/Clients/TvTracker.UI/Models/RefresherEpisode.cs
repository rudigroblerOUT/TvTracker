namespace TvTracker.UI.Models;

/// <param name="Why">"left-off", "season-premiere", "before-you-stopped", "season-best", "last-season-finale",
/// "last-season-best" or "two-parter".</param>
public record RefresherEpisode(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, string Title, int Minutes, double? Rating,
    int? YourStars, string Why);
