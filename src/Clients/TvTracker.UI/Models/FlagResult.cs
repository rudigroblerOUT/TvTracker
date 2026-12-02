namespace TvTracker.UI.Models;

/// <summary>
/// The result of flagging a comment or community insight (see Ratings.API's CommunityApi).
/// </summary>
public record FlagResult(bool Hidden, bool MarkedSpoiler);
