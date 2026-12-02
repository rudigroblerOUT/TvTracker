namespace TvTracker.InsightsEngine;

/// <summary>
/// How often comparable shows came back after the season this show is on: a weak signal, stated as such.
/// </summary>
/// <param name="Share">Comparable shows that got another season, 0-1.</param>
/// <param name="Comparable">How many seasons of comparable shows it's based on.</param>
/// <param name="Basis">What made them comparable, e.g. "rated 8-8.5 after their second season, since 2020".</param>
/// <param name="Overall">The share for every show in the catalog, for comparison.</param>
public record RenewalOutlook(int AfterSeason, double Share, int Comparable, string Basis, double Overall);
