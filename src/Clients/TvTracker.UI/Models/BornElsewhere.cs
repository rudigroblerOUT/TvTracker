namespace TvTracker.UI.Models;

/// <param name="Lead">Among the first three billed.</param>
public record BornElsewhere(Guid PersonId, string Name, string? PhotoUrl, string? Character, string BornIn, bool Lead);
