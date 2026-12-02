namespace TvTracker.UI.Models;

public record KnownFace(Guid PersonId, string Name, string? Character, IReadOnlyList<KnownFrom> From);
