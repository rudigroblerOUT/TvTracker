namespace TvTracker.UI.Models;

/// <param name="Origin">"saved", "catalog" or "source".</param>
public record ResearchFactOption(string Value, string Origin, Guid? SourceId, string? SourceTitle);
