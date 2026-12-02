namespace TvTracker.UI.Models;

/// <param name="AtRisk">Alive, but nothing watched yet today (this week).</param>
public record Streak(int Current, int Longest, DateOnly? LongestFrom, DateOnly? LongestTo, bool AtRisk);
