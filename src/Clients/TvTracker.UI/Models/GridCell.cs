namespace TvTracker.UI.Models;

public record GridCell(Guid EpisodeId, int Season, int Number, string Title, double? Rating, bool Aired);
