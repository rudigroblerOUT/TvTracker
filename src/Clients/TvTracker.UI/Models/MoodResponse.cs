namespace TvTracker.UI.Models;

public record MoodResponse(bool Available, IReadOnlyList<MoodFit> Fits);
