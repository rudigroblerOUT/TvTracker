namespace TvTracker.UI.Models;

/// <param name="CreditsPending">Their credits aren't fetched yet.</param>
public record Maker(Guid PersonId, string Name, string? PhotoUrl, IReadOnlyList<string> Roles, bool CreditsPending, IReadOnlyList<MadeShow> Shows);
