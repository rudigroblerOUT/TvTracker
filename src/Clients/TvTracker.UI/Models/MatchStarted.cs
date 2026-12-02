namespace TvTracker.UI.Models;

/// <param name="Nameable">The caller's shows a result could name: what they may take out before their side is used.</param>
public record MatchStarted(string Token, IReadOnlyList<MatchShow> Nameable);
