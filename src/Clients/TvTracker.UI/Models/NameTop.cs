namespace TvTracker.UI.Models;

/// <param name="Women">Played by women, by the actor's gender on TVmaze.</param>
public record NameTop(int Characters, IReadOnlyList<NameCount> Women, IReadOnlyList<NameCount> Men, IReadOnlyList<NameDecadeTop> Decades);
