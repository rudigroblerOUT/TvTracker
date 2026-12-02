namespace TvTracker.UI.Models;

public record MixtapeLink(Guid ShowId, int Closeness, IReadOnlyList<string> SharedGenres);
