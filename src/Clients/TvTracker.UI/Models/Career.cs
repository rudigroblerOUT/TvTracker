namespace TvTracker.UI.Models;

/// <param name="Shows">Shows they're credited on behind the camera, across TVmaze.</param>
/// <param name="Prolific">Credited on at least 10 shows.</param>
public record Career(int Shows, int Created, int ExecutiveProduced, bool Prolific, IReadOnlyList<string> NotableShows);
