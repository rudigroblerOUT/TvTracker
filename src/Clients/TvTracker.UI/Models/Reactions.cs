namespace TvTracker.UI.Models;

public record Reactions(IReadOnlyList<ReactionCount> Counts, string? Mine);
