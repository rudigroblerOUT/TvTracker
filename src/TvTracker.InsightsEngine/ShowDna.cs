namespace TvTracker.InsightsEngine;

/// <summary>
/// The show's DNA: traits of its form, rhythm and quality (see <see cref="TvTracker.IntegrationEvents.DnaTraits"/>),
/// in that list's order. Traits without enough data are left out.
/// </summary>
public record ShowDna(IReadOnlyList<DnaTrait> Traits);
