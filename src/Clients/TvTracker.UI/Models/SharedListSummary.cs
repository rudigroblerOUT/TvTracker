namespace TvTracker.UI.Models;

public record SharedListSummary(Guid ListId, string Name, string? Description, int Shows, DateTime UpdatedAtUtc);
