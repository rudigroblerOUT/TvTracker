namespace TvTracker.UI.Models;

/// <summary>
/// Someone on the app, as Social.API describes them to the caller.
/// </summary>
/// <param name="Requested">The user asked to follow this private profile and is waiting for approval.</param>
/// <param name="BlockedByYou">On the user's block list.</param>
public record SocialPerson(string UserId, string DisplayName, int Followers, int Following, bool IsFollowing, bool FollowsYou, bool IsYou,
    bool Private = false, bool Requested = false, bool BlockedByYou = false, string? Avatar = null);
