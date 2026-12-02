namespace TvTracker.UI.Models;

/// <param name="More">How many more Wikiquote has for the episode; the page shows a few and links the rest.</param>
public record EpisodeQuotes(Guid EpisodeId, string PageUrl, IReadOnlyList<QuoteText> Quotes, int More);
