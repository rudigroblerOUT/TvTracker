namespace TvTracker.UI.Models;

/// <param name="Career">Their career behind the camera (from TVmaze); null when not known.</param>
/// <param name="Made">Catalog shows they created or executive produced.</param>
public record PersonDetail(Guid Id, string Name, string? PhotoUrl, DateOnly? Birthday, DateOnly? Deathday, string? Gender, string? Country,
    IReadOnlyList<PersonCredit> Credits, Career? Career, IReadOnlyList<MadeCredit>? Made);
