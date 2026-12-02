namespace TvTracker.UI.Models;

public record NetworkReport(string Network, int Shows, int Ended, double? AverageRating, NetworkEndings? Endings,
    NetworkRenewals? Renewals, int? MedianWaitDays, int Waits, double DropsAtOnce, IReadOnlyList<NetworkShow> Best,
    IReadOnlyList<NetworkShow> GreatEndings);
