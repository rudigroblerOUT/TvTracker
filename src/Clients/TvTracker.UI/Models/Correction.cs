namespace TvTracker.UI.Models;

/// <summary>
/// A suggested fix to show or episode data. Status: pending, accepted, rejected or reverted.
/// </summary>
public record Correction(Guid Id, Guid ShowId, Guid? EpisodeId, string Field, string? CurrentValue, string SuggestedValue,
    string? Note, string? Context, string DisplayName, string Status, string? ReviewedBy, DateTime? ReviewedAtUtc, DateTime CreatedAtUtc);
