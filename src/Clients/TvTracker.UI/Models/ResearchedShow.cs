namespace TvTracker.UI.Models;

public record ResearchedShow(Guid ShowId, string Title, int? Version, DateTime? SavedAtUtc, DateTime UpdatedAtUtc);
