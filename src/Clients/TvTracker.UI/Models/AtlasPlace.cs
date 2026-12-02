namespace TvTracker.UI.Models;

public record AtlasPlace(string PlaceId, string Name, string? Country, double Latitude, double Longitude, IReadOnlyList<AtlasShow> Shows);
