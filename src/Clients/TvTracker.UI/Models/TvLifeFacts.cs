namespace TvTracker.UI.Models;

public record TvLifeFacts(int OlderThanYou, TvLifeShow? Oldest, int? OldestYear, TvLifeShow? BornWith, int? BiggestYear, int TotalMinutes, int ShowsWatched);
