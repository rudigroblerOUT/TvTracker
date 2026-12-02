namespace TvTracker.UI.Models;

/// <param name="Picks">The shows a guest picked, offered as follows once they have an account.</param>
public record MatchClaimed(MatchView Match, IReadOnlyList<MatchShow> Picks);
