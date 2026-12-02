namespace TvTracker.UI.Models;

/// <param name="AffiliatesOff">Affiliate links are switched off, so there is no commission in the figures.</param>
public record FinancialStatement(DateOnly From, DateOnly To, decimal FeePercent, decimal FeeFixed, IReadOnlyList<FinancialBook> Books,
    IReadOnlyList<string> Categories, bool AffiliatesOff);
