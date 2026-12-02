namespace TvTracker.UI.Models;

/// <summary>
/// "Fits your time off" (see Analytics.API's TimeOffApi).
/// </summary>
public record TimeOff(int BudgetMinutes, IReadOnlyList<TimeOffShow> Fits, TimeOffMix? Mix);
