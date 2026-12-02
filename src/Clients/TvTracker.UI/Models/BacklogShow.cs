namespace TvTracker.UI.Models;

/// <param name="Verdict">"start-next", "worth-it", "long", "ends-badly" or "let-it-go".</param>
public record BacklogShow(Guid ShowId, string Title, string? PosterUrl, int Episodes, int Minutes, int? CutMinutes, double Value,
    string Verdict, IReadOnlyList<string> Reasons);
