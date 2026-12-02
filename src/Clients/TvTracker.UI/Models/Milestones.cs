namespace TvTracker.UI.Models;

/// <summary>
/// Shows' milestone episodes (100th, 200th, …) coming up and just aired.
/// </summary>
public record Milestones(IReadOnlyList<Milestone> Upcoming, IReadOnlyList<Milestone> Reached);
