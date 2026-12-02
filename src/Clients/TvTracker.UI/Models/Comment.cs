namespace TvTracker.UI.Models;

/// <param name="HiddenReason">Only on the user's own hidden comment: "flags", "held" or "moderator".</param>
/// <param name="GifId">The GIPHY id of its GIF, if it has one and GIFs are on.</param>
public record Comment(Guid Id, string DisplayName, string? Text, bool IsSpoiler, bool IsMine, DateTime CreatedAtUtc,
    string? HiddenReason = null, bool FlaggedByMe = false, string? GifId = null, DateTime? EditedAtUtc = null);
