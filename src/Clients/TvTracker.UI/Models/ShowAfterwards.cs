namespace TvTracker.UI.Models;

/// <summary>
/// Where a show's cast went next: each member's main roles since the show ended (or, running, since it started).
/// </summary>
public record ShowAfterwards(Guid ShowId, bool Ended, DateOnly Since, int CastCount, int WentOn, int CreditsPending, BiggestRole? Biggest,
    IReadOnlyList<CastAfterwards> Cast);
