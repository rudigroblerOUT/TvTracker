namespace TvTracker.UI.Models;

/// <summary>
/// Each main cast member's age at a show's latest episode, and who grew up on screen.
/// </summary>
/// <param name="MedianAge">The living cast's median age at the latest episode, from four ages up.</param>
public record CastAges(Guid ShowId, DateOnly FirstAired, DateOnly LastAired, bool Ended, int? MedianAge, IReadOnlyList<CastAge> Members);
