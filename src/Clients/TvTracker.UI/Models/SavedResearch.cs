namespace TvTracker.UI.Models;

public record SavedResearch(Guid ShowId, int Version, string Insight, IReadOnlyList<SavedResearchFact> Facts, IReadOnlyList<SavedResearchSource> Sources,
    DateTime SavedAtUtc, string SavedBy);
