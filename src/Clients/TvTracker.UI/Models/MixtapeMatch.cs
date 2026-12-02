namespace TvTracker.UI.Models;

/// <param name="Links">How it relates to each of the mixtape's shows, in the same order.</param>
public record MixtapeMatch(ShowSummary Show, int Fit, IReadOnlyList<MixtapeLink> Links);
