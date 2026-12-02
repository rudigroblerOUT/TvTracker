namespace TvTracker.UI.Models;

/// <summary>
/// The payment provider's rate, for the fee estimate (Financials.API).
/// </summary>
/// <param name="Set">True when an admin set it; false when it's the configured rate.</param>
public record FeeSettings(decimal Percent, decimal Fixed, bool Set);
