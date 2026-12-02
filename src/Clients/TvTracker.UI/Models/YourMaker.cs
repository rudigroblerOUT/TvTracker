namespace TvTracker.UI.Models;

/// <param name="Pending">Their credits aren't in yet, so what else they made is unknown for now.</param>
public record YourMaker(Guid PersonId, string Name, string? PhotoUrl, double Love, IReadOnlyList<ShowRef> LovedShows, int OtherShows,
    bool Pending = false);
