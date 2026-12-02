namespace TvTracker.UI.Models;

/// <param name="Role">"owner", "member" or "none".</param>
/// <param name="Active">Whether the owner pays for the family plan now.</param>
/// <param name="InviteToken">The invite link's secret, for the owner; null while invites are off.</param>
public record FamilyInfo(string Role, bool Active, string? OwnerName, IReadOnlyList<FamilyMemberInfo> Members, int Seats, string? InviteToken);
