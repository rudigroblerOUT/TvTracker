namespace TvTracker.UI.Models;

/// <summary>
/// A fine-grained genre the catalog discovered ("Sports comedy"), by its slug for /nanogenres/{slug}.
/// </summary>
public record NanogenreRef(string Slug, string Name);
