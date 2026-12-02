namespace TvTracker.UI.Models;

/// <summary>
/// A viewer's tip about a show or an episode, ranked by how many found it helpful.
/// </summary>
/// <param name="HiddenReason">Only on the user's own hidden insight.</param>
public record CommunityInsight(Guid Id, Guid ShowId, Guid? EpisodeId, string DisplayName, string Text, bool IsSpoiler, int Helpful,
    bool VotedHelpful, bool IsMine, bool FlaggedByMe, string? HiddenReason, DateTime CreatedAtUtc);
