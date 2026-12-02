namespace TvTracker.UI.Models;

public record CastAfterwards(Guid PersonId, string Name, string? PhotoUrl, string? Character, bool CreditsFetched, IReadOnlyList<NextRole> Roles);
