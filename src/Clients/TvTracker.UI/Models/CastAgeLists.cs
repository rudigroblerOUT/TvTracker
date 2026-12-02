namespace TvTracker.UI.Models;

public record CastAgeLists(IReadOnlyList<CastAgeShow> GrewUp, IReadOnlyList<CastAgeShow> Youngest, IReadOnlyList<CastAgeShow> Oldest);
