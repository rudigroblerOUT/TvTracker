namespace TvTracker.UI.Models;

/// <summary>
/// A user on the admins' plans page.
/// </summary>
public record PlanUser(string UserId, string DisplayName, string? Email, string Plan, DateTime? PlanChangedAtUtc);
