namespace TvTracker.UI.Models;

/// <summary>
/// Six degrees: the shortest chain of shared actors from one show to another.
/// </summary>
/// <param name="OutsideCatalog">Shows along the chain that aren't in the catalog.</param>
public record DegreesResult(DegreesShow From, DegreesShow To, int Degrees, IReadOnlyList<DegreesLink> Links, int OutsideCatalog);
