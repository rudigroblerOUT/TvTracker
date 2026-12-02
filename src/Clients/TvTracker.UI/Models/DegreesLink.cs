namespace TvTracker.UI.Models;

public record DegreesLink(Guid PersonId, string Name, string? PhotoUrl, DegreesShow From, string? CharacterInFrom, DegreesShow To, string? CharacterInTo);
