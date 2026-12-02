namespace TvTracker.UI.Models;

/// <summary>
/// A currency's books: its months, newest first, their totals, and today's monthly rate. Currencies are never added
/// together or converted.
/// </summary>
public record FinancialBook(string Currency, IReadOnlyList<FinancialRow> Months, FinancialRow Total, decimal Recurring, decimal RunningCosts,
    decimal RunRate, IReadOnlyList<FinancialCategory> CostsByCategory);
