namespace TvTracker.UI.Models;

public record Feed(IReadOnlyList<FeedItem> Items, DateTime? NextBefore);
