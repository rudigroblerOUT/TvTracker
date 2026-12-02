namespace TvTracker.UI.Models;

/// <summary>
/// Same name's lists: comebacks, the same title abroad, and the same title years apart.
/// </summary>
public record NamesakeLists(IReadOnlyList<NamesakePair> Back, IReadOnlyList<NamesakePair> Abroad, IReadOnlyList<NamesakePair> YearsApart);
