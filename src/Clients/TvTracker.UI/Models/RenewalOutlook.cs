namespace TvTracker.UI.Models;

/// <param name="Share">Comparable shows that came back, 0-1.</param>
/// <param name="Basis">What made them comparable, e.g. "rated 8.0-8.5 after their second season".</param>
/// <param name="Overall">The share for every show in the catalog.</param>
public record RenewalOutlook(int AfterSeason, double Share, int Comparable, string Basis, double Overall);
