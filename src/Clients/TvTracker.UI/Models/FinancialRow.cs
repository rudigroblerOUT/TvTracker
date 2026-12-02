namespace TvTracker.UI.Models;

/// <summary>
/// One month of the books in one currency (Financials.API).
/// </summary>
/// <param name="Month">The month's first day.</param>
/// <param name="Fees">The estimate of what the payment provider kept.</param>
public record FinancialRow(DateOnly Month, decimal Subscriptions, decimal Affiliates, decimal Fees, decimal Costs, decimal Net)
{
    public decimal Income => Subscriptions + Affiliates;
}
