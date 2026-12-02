namespace TvTracker.UI.Models;

public record ModerationQueue(IReadOnlyList<ModeratedPost> Posts, IReadOnlyList<Correction> Corrections, IReadOnlyList<Correction> Accepted,
    IReadOnlyList<ModerationLogItem> Log);
