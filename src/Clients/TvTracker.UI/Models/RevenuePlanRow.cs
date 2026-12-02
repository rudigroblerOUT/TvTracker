namespace TvTracker.UI.Models;

/// <param name="Cancelling">Of <paramref name="Active"/>, those set to end with the period they've paid for.</param>
public record RevenuePlanRow(string Plan, string Name, string Interval, int Active, int Cancelling);
