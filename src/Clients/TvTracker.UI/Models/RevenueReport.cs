namespace TvTracker.UI.Models;

public record RevenueReport(DateOnly From, DateOnly To, int Accounts, int NewAccounts, int PayingAccounts, int OnPaidPlan, double PaidShare,
    IReadOnlyList<Money> MonthlyRecurring, IReadOnlyList<Money> Received, int CheckoutsStarted, int CheckoutsCompleted, int NewSubscriptions,
    int Ended, IReadOnlyList<RevenuePlanRow> Plans, IReadOnlyList<RevenueDay> Days);
