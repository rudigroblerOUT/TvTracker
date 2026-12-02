namespace TvTracker.UI.Models;

// Identity

/// <param name="Avatar">The picture to show (see <c>Avatar.razor</c>): the uploaded one's path, else <paramref name="AvatarUrl"/>, else null.</param>
/// <param name="AvatarUploaded">Whether <paramref name="Avatar"/> is a picture they uploaded.</param>
public record Profile(string UserId, string DisplayName, string? Email, string? AvatarUrl, string TimeZone, string Region, string Language,
    string? Avatar = null, bool AvatarUploaded = false);
