namespace TvTracker.UI.Models;

/// <param name="Noted">Skipped by moderators' notes rather than ratings.</param>
public record SkipRun(int SeasonNumber, int FromEpisode, int ToEpisode, int Episodes, int Minutes, double? AverageRating, double SeasonAverage,
    bool Noted = false);
