namespace TvTracker.UI.Models;

public record FriendOnShow(string UserId, string DisplayName, bool Following, PeerProgress Progress, int? Stars, string? Avatar = null);
