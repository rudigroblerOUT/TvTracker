namespace TvTracker.UI.Models;

public record EpisodeLengthLists(IReadOnlyList<LengthChange> Longer, IReadOnlyList<LengthChange> Shorter);
