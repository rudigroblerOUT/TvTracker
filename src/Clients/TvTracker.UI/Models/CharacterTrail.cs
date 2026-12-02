namespace TvTracker.UI.Models;

/// <summary>
/// Every show where an actor plays the same character, by premiere (see Catalog.API's CharacterApi).
/// </summary>
public record CharacterTrail(Guid PersonId, string PersonName, string? PhotoUrl, string Character, IReadOnlyList<TrailShow> Shows);
