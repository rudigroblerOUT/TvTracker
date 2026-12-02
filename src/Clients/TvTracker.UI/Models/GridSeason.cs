namespace TvTracker.UI.Models;

/// <param name="Average">The mean of its rated episodes, from three up.</param>
public record GridSeason(int Number, double? Average, IReadOnlyList<GridCell> Episodes);
