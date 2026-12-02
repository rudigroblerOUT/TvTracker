namespace TvTracker.UI.Models;

public record MyMatch(string Token, string State, string Role, string? OtherName, int? Score, DateTime CreatedAtUtc, DateTime? DoneAtUtc);
