namespace TvTracker.UI.Models;

public record FingerprintMatch(Guid ShowId, string Title, string? PosterUrl, double Similarity, List<string> SharedTraits);
