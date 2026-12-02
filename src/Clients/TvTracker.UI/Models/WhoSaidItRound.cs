namespace TvTracker.UI.Models;

/// <summary>
/// A round of Who said it?: lines from episodes the player has watched, or popular first episodes.
/// </summary>
public record WhoSaidItRound(bool FromWatched, IReadOnlyList<WhoSaidItQuestion> Questions);
