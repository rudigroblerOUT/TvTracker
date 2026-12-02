namespace TvTracker.UI.Models;

/// <param name="Shared">Shown on the owner's Social page to the people who can see them.</param>
/// <param name="LinkToken">The secret in the list's link; null without one.</param>
public record ListDetail(Guid Id, string Name, string? Description, IReadOnlyList<ListItem> Items, DateTime UpdatedAtUtc, bool Shared = false,
    string? LinkToken = null);
