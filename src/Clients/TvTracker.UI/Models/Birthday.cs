namespace TvTracker.UI.Models;

/// <param name="Turns">Their age on the day asked about: what they turn, or would have turned.</param>
/// <param name="Milestone">A round birthday (every ten years from 30) for the living.</param>
public record Birthday(Guid PersonId, string Name, string? PhotoUrl, DateOnly Born, DateOnly? Died, int Turns, bool Milestone, BirthdayRole KnownFor,
    int Shows);
