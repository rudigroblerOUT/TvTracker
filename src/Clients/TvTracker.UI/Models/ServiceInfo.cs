namespace TvTracker.UI.Models;

/// <param name="MonthlyUsd">Cheapest US plan a month; 0 free; null unknown.</param>
/// <param name="Logo">The icon as a data: URI; null when it couldn't be fetched.</param>
public record ServiceInfo(string Key, string Name, decimal? MonthlyUsd, string? Note, string? Logo, IReadOnlyList<string> Networks);
