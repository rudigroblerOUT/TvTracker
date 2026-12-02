namespace TvTracker.UI.Models;

/// <summary>
/// Network report cards: every network with enough catalog shows, and the whole catalog to compare with.
/// </summary>
public record NetworkReportCards(NetworkReport? Baseline, IReadOnlyList<NetworkReport> Networks);
