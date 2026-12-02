namespace TvTracker.UI.Models;

/// <param name="Why">"series-premiere", "season-premiere", "season-finale", "series-finale", "two-parter",
/// "best-of-season", "above-average", "unrated", "below-average" (skipped), "noted-essential" or "noted-skippable".</param>
/// <param name="Note">A moderator's reason, for a noted episode, with its source.</param>
public record CutEpisode(Guid EpisodeId, int EpisodeNumber, string Title, double? Rating, bool Keep, string Why, bool Watched,
    string? Note = null, string? NoteSource = null);
