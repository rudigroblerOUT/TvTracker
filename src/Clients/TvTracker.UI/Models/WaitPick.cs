namespace TvTracker.UI.Models;

public record WaitPick(Guid ShowId, string Title, string? PosterUrl, int Episodes, int Minutes, double Value, string? Landing,
    double Alike, DateOnly FinishesAround, int DaysToSpare, IReadOnlyList<string> Reasons);
