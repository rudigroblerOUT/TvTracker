namespace TvTracker.UI.Models;

/// <summary>
/// What subscriptions bring in, for admins (Identity.API's report).
/// </summary>
/// <param name="PayingAccounts">Accounts with a running subscription of their own.</param>
/// <param name="OnPaidPlan">Accounts on a paid plan however they came by it (their own, a family's, an admin's).</param>
/// <param name="PaidShare">Paying accounts of all accounts, 0 to 1.</param>
/// <param name="MonthlyRecurring">What running subscriptions come to a month, per currency.</param>
/// <param name="Received">Payments received in the window, per currency.</param>
/// <summary>
/// Something the business pays for, entered by an admin on the financials page.
/// </summary>
/// <param name="Recurrence">"monthly", "yearly" (counted a twelfth a month) or "once".</param>
public record CostItem(Guid Id, string Name, string Category, decimal Amount, string Currency, string Recurrence, DateOnly StartsOn,
    DateOnly? EndsOn, string? Notes);
