namespace TvTracker.UI.Models;

/// <param name="RuntimeEstimated">The provider has no runtime; it's the show's typical one.</param>
/// <param name="SeenBy">Planning for two: "you" or "them" when one of the two has seen it already; null when new to both.</param>
public record TonightEpisode(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, string Title, int RuntimeMinutes, bool RuntimeEstimated,
    string? SeenBy = null);
