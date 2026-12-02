namespace TvTracker.UI.Models;

public record ShowMakers(Guid ShowId, IReadOnlyList<Maker> Makers);
