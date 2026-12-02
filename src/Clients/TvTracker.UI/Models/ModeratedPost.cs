namespace TvTracker.UI.Models;

/// <param name="Kind">"comment" or "insight".</param>
public record ModeratedPost(string Kind, Guid Id, Guid ShowId, Guid? EpisodeId, string Author, string Text, bool IsSpoiler,
    string? HiddenReason, DateTime CreatedAtUtc, IReadOnlyList<PostFlag> Flags);
