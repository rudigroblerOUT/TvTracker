namespace TvTracker.UI.Models;

/// <param name="Change">Last against first, as a share (0.5 is half as long again).</param>
public record LengthChange(Guid ShowId, string Title, string? PosterUrl, int FirstSeason, int FirstMinutes, int LastSeason, int LastMinutes,
    double Change, SeasonJump? Jump);
