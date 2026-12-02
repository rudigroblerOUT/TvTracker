namespace TvTracker.UI.Models;

/// <param name="PersonId">Empty in responses cached before people had pages (e.g. offline on mobile); don't link then.</param>
/// <param name="TrailShows">Shows where the actor plays this character, this one included (Catalog.API's CharacterApi).</param>
public record CastMember(string Name, string? Character, string? PhotoUrl, Guid PersonId, int TrailShows = 0);
