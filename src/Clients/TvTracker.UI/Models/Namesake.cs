namespace TvTracker.UI.Models;

/// <param name="ShowId">Its catalog id when it's in the catalog too.</param>
/// <param name="SharedCast">The show's actors credited in this one too: a comeback rather than a namesake.</param>
public record Namesake(string ExternalId, Guid? ShowId, string Title, string? PosterUrl, int? Year, int? EndYear, string? Network, string? Country,
    string? Language, string? Kind, double? Rating, IReadOnlyList<SharedActor> SharedCast);
