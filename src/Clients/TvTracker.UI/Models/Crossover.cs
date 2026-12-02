namespace TvTracker.UI.Models;

/// <summary>
/// A crossover event across a universe's shows (see Catalog.API's CrossoverApi); parts in air order.
/// </summary>
public record Crossover(Guid Id, string Name, Guid UniverseId, string UniverseName, DateTimeOffset StartsAtUtc, IReadOnlyList<CrossoverPart> Parts);
