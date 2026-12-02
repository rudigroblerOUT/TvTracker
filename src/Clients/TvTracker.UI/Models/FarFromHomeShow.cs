namespace TvTracker.UI.Models;

public record FarFromHomeShow(Guid ShowId, string Title, string? PosterUrl, string SetIn, IReadOnlyList<BornElsewhere> Leads);
