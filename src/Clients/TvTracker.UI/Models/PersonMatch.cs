namespace TvTracker.UI.Models;

/// <summary>
/// A person found by name, with the shows they're best known for.
/// </summary>
public record PersonMatch(Guid Id, string Name, string? PhotoUrl, IReadOnlyList<string> KnownFor);
