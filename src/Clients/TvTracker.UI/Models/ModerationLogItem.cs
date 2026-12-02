namespace TvTracker.UI.Models;

public record ModerationLogItem(string Moderator, string Action, string TargetKind, Guid TargetId, string? Summary, DateTime AtUtc);
