namespace TvTracker.UI.Models;

/// <summary>
/// Affiliate links, measured, for admins: clicks, conversions and commission over a window of days.
/// </summary>
public record AffiliateReport(DateOnly From, DateOnly To, int Clicks, int AffiliatedClicks, int Conversions, IReadOnlyList<Money> Revenue,
    IReadOnlyList<AffiliateServiceRow> Services, IReadOnlyList<AffiliateBreakdown> Surfaces, IReadOnlyList<AffiliateBreakdown> Plans,
    IReadOnlyList<AffiliateDay> Days, IReadOnlyList<AffiliateShowRow> Shows, IReadOnlyList<AffiliateProgramInfo> Programs);
