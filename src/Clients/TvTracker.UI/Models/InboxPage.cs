namespace TvTracker.UI.Models;

public record InboxPage(IReadOnlyList<InboxItem> Items, int UnreadCount);
