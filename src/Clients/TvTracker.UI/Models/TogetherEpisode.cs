namespace TvTracker.UI.Models;

/// <param name="SeenBy">"you" or "them" when one has seen it already; null when new to both.</param>
public record TogetherEpisode(Guid EpisodeId, int SeasonNumber, int EpisodeNumber, int RuntimeMinutes, bool RuntimeEstimated, string? SeenBy);
