namespace TvTracker.UI.Models;

/// <summary>
/// "Where do I know them from?" for a show's cast (see Analytics.API's KnownFacesApi).
/// </summary>
public record KnownFaces(Guid ShowId, int CastCount, IReadOnlyList<KnownFace> People);
