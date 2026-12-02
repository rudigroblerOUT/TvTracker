namespace TvTracker.UI.Models;

public record Wait(Guid ShowId, string Title, string? PosterUrl, string Kind, DateOnly BackAt, int? SeasonNumber, int DaysLeft,
    int BudgetMinutes, IReadOnlyList<WaitPick> Picks);
