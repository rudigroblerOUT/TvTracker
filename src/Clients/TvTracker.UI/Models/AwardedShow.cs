namespace TvTracker.UI.Models;

/// <param name="Wins">Award wins on Wikidata; null when only saved research has them.</param>
/// <param name="Checked">From saved research, checked by a moderator.</param>
public record AwardedShow(Guid ShowId, string Title, string? PosterUrl, int? Wins, string Summary, bool Checked, string? SourceUrl);
