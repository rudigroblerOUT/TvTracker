namespace TvTracker.UI.Models;

/// <param name="UserId">Given to the owner only, to remove them.</param>
public record FamilyMemberInfo(string? UserId, string DisplayName, DateTime JoinedAtUtc);
