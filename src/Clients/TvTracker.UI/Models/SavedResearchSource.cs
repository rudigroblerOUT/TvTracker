namespace TvTracker.UI.Models;

public record SavedResearchSource(int Number, Guid Id, string Kind, string Title, string Url, DateTime RetrievedAtUtc);
