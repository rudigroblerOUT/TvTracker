namespace TvTracker.UI.Models;

/// <param name="Shows">Oldest first.</param>
public record Universe(Guid Id, string Name, IReadOnlyList<UniverseShow> Shows, IReadOnlyList<UniverseLink> Links);
