namespace TvTracker.UI.Models;

/// <param name="Traits">In <see cref="TvTracker.IntegrationEvents.DnaTraits.All"/> order; traits without enough data are missing.</param>
public record ShowDna(IReadOnlyList<DnaTrait> Traits);
