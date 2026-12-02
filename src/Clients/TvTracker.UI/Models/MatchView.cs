namespace TvTracker.UI.Models;

/// <param name="State">"open" or "done".</param>
/// <param name="You">"inviter" or "friend" when signed in as one of the two.</param>
/// <param name="OtherUserId">The other member, when both are members and the caller is one of them.</param>
public record MatchView(string Token, string State, string? InviterName, string? FriendName, string? You, TasteMatchResult? Result,
    IReadOnlyList<MatchShow>? Nameable, string? GuestKey, string? OtherUserId = null, int MinPicks = 3, int MaxPicks = 8);
