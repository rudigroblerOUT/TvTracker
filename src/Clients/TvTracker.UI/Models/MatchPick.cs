namespace TvTracker.UI.Models;

public record MatchPick(Guid ShowId, string Title, string? PosterUrl, IReadOnlyList<string> FromInviter, IReadOnlyList<string> FromFriend,
    IReadOnlyList<string> FromBoth);
