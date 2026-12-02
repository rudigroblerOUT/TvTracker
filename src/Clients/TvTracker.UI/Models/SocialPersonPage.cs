namespace TvTracker.UI.Models;

/// <param name="Shares">Whether they share their activity; when not, <paramref name="Activity"/> is empty.</param>
/// <param name="CanSee">False for a private profile the user isn't an approved follower of: only the name shows.</param>
public record SocialPersonPage(SocialPerson Person, bool Shares, IReadOnlyList<FeedItem> Activity, bool CanSee = true,
    IReadOnlyList<SharedListSummary>? Lists = null);
