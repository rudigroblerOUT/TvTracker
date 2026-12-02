namespace TvTracker.UI.Models;

/// <summary>
/// Memorable lines from Wikiquote: a few for the show page, and which episodes have lines.
/// </summary>
/// <param name="FromEpisode">The episode <paramref name="Lines"/> come from, when the show's page has none about the whole show.</param>
public record ShowQuotes(Guid ShowId, string PageUrl, IReadOnlyList<QuoteText> Lines, QuoteEpisode? FromEpisode, int Total,
    IReadOnlyList<QuoteEpisode> Episodes);
