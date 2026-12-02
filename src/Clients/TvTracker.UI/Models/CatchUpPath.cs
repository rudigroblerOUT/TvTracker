namespace TvTracker.UI.Models;

/// <param name="Verdict">"comfortable", "doable", "tight", "behind", or null without a pace.</param>
public record CatchUpPath(int Episodes, int Minutes, double EpisodesPerWeek, int MinutesPerWeek, string? Verdict, DateOnly? StartBy);
