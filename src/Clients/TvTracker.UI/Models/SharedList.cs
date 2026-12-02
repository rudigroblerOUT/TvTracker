namespace TvTracker.UI.Models;

public record SharedList(Guid ListId, SocialPerson Owner, string Name, string? Description, IReadOnlyList<ListShow> Shows, DateTime UpdatedAtUtc);
