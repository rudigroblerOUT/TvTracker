namespace TvTracker.UI.Models;

/// <summary>
/// What the user's services cost per hour they watch, over the last and next WindowDays.
/// </summary>
public record ServicesReport(int WindowDays, decimal MonthlyUsd, int UnknownPrices, int Minutes, IReadOnlyList<ServiceUse> Services,
    IReadOnlyList<ServiceUse> Missing, string PricesAsOf);
