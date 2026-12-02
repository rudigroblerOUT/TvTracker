namespace TvTracker.UI.Models;

/// <summary>
/// Your TV life: each year since the viewer was born, with the catalog's biggest premieres and finales and their own watching.
/// </summary>
public record TvLife(int Born, IReadOnlyList<TvLifeYear> Years, TvLifeFacts Facts);
