namespace TvTracker.UI.Models;

/// <param name="Requests">Follow requests waiting for the user's approval.</param>
public record MySocial(string UserId, string DisplayName, bool ShareActivity, int Followers, int Following, bool Private = false, int Requests = 0);
