namespace TvTracker.UI.Models;

public record SaveCostItem(string? Name, string? Category, decimal Amount, string? Currency, string? Recurrence, DateOnly StartsOn,
    DateOnly? EndsOn, string? Notes);
