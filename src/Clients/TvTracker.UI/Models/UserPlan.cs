namespace TvTracker.UI.Models;

/// <summary>
/// The caller's plan, from Identity.
/// </summary>
/// <param name="Plan">The plan they get: their own, or the family plan they're in.</param>
/// <param name="Purchased">The plan they pay for themselves.</param>
public record UserPlan(string Plan, string Name, int? MaxLists, bool ShareLists, DateTime? ChangedAtUtc, string Purchased = "free",
    bool TrackServices = false);
