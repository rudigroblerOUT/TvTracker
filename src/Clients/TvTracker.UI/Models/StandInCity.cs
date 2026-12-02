namespace TvTracker.UI.Models;

public record StandInCity(string PlaceId, string Name, string? Country, IReadOnlyList<StandInShow> Shows);
