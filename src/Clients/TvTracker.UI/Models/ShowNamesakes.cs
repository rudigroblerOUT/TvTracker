namespace TvTracker.UI.Models;

/// <summary>
/// Other shows with a show's title (Same name); <paramref name="Checked"/> is false until the show has been looked up.
/// </summary>
public record ShowNamesakes(string? Country, IReadOnlyList<Namesake> Namesakes, bool Checked);
