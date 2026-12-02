namespace TvTracker.UI.Models;

/// <summary>
/// A list as its link shows it to anyone: no owner.
/// </summary>
public record LinkedList(string Name, string? Description, IReadOnlyList<LinkedListItem> Items, DateTime UpdatedAtUtc);
