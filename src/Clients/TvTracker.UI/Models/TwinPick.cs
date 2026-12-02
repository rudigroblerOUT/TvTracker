namespace TvTracker.UI.Models;

/// <param name="Loved">How many twins rated it 4 or 5 stars.</param>
public record TwinPick(Guid ShowId, string Title, string? PosterUrl, int Loved, double Stars, double? Rating);
