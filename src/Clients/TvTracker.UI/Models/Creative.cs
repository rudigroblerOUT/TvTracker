namespace TvTracker.UI.Models;

/// <summary>
/// Someone who made a show: a creator, developer or executive producer.
/// </summary>
public record Creative(Guid PersonId, string Name, string? PhotoUrl, IReadOnlyList<string> Roles, Career? Career, IReadOnlyList<ShowRef> OtherShows)
{
    public bool IsCreator => Roles.Contains("Creator") || Roles.Contains("Developer");
}
