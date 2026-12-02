namespace TvTracker.UI.Models;

/// <param name="IsNew">Premiering soon or in the last year.</param>
public record Reunion(ReunionShow Show, ReunionSource From, IReadOnlyList<ReunionPerson> People, double Score, bool IsNew);
