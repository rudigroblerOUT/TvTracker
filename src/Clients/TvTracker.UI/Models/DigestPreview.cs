namespace TvTracker.UI.Models;

/// <summary>
/// The weekly digest as it would go out now (Notifications.API).
/// </summary>
public record DigestPreview(string Subject, IReadOnlyList<DigestSection> Sections);
