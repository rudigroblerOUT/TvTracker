namespace TvTracker.InsightsEngine;

/// <param name="Decided">Seasons whose fate is known: every season but a running show's latest.</param>
/// <param name="Renewed">Of those, followed by another season.</param>
public record NetworkRenewals(int Decided, int Renewed);
