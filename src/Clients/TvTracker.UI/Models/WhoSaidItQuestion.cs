namespace TvTracker.UI.Models;

public record WhoSaidItQuestion(Guid ShowId, string ShowTitle, string? PosterUrl, Guid EpisodeId, int SeasonNumber, int EpisodeNumber,
    string Line, IReadOnlyList<string> Options, string Answer, string PageUrl);
