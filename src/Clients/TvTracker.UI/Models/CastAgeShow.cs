namespace TvTracker.UI.Models;

/// <param name="Members">Those who grew up on screen, in the grew-up list; otherwise empty.</param>
public record CastAgeShow(Guid ShowId, string Title, string? PosterUrl, int FirstYear, int LastYear, int? MedianAge, IReadOnlyList<CastAge> Members);
