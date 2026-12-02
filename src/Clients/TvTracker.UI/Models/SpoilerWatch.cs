namespace TvTracker.UI.Models;

/// <summary>
/// Spoiler watch: the viewer's shows with recent unwatched episodes, riskiest first.
/// </summary>
public record SpoilerWatch(IReadOnlyList<SpoilerRisk> Shows);
