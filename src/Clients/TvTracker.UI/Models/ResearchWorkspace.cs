namespace TvTracker.UI.Models;

/// <summary>
/// Research workspace for moderators (see Research.API's ResearchApi).
/// </summary>
public record ResearchWorkspace(Guid ShowId, string Title, DateTime? GatheredAtUtc, string? Draft, DateTime? DraftingSinceUtc, string? DraftProblem,
    IReadOnlyList<ResearchSourceItem> Sources, IReadOnlyList<ResearchFact> Facts, SavedResearch? Saved, IReadOnlyList<ResearchVersion> Versions,
    IReadOnlyList<string> Notes, string Model, bool TmdbConfigured, DateTime? AssistantPreparedAtUtc = null, string? AssistantReason = null);
