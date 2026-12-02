namespace TvTracker.UI.Models;

/// <summary>
/// Shows linked by shared characters (see Catalog.API's Universes).
/// </summary>
/// <param name="ToYear">The year of its last episode; null while any of its shows is still running.</param>
public record UniverseSummary(Guid Id, string Name, int ShowCount, int CharacterCount, int? FromYear, int? ToYear, IReadOnlyList<ShowSummary> Posters);
