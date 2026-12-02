namespace TvTracker.UI.Models;

/// <param name="AgeAtLatest">At the latest episode, or at their death when that came first.</param>
/// <param name="AgeAtStart">At the first episode; given only for those who grew up on screen.</param>
public record CastAge(Guid PersonId, string Name, string? Character, string? PhotoUrl, int AgeAtLatest, int? AgeAtStart, bool GrewUp, DateOnly? DiedAt);
