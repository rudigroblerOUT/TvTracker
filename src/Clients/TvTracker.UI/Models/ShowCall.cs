namespace TvTracker.UI.Models;

/// <summary>
/// Call it on a show: its next season to call, the caller's call, and once called, the model's and the crowd's.
/// </summary>
/// <param name="SeasonNumber">The season open to a call; null for an ended show.</param>
/// <param name="Crowd">Everyone's average call; null under 5 callers or before the caller has called.</param>
public record ShowCall(int? SeasonNumber, DateTimeOffset? PremieresAtUtc, double? Mine, CallRange? Model, CrowdCall? Crowd,
    IReadOnlyList<SeasonCallInfo> Past);
