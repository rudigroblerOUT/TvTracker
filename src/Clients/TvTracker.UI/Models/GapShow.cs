namespace TvTracker.UI.Models;

public record GapShow(Guid ShowId, string Title, string? PosterUrl, SeasonGap? Gap, WaitingNow? Now);
