namespace TvTracker.UI.Models;

public record NameDecadeTop(int Decade, int Characters, IReadOnlyList<NameCount> Women, IReadOnlyList<NameCount> Men);
