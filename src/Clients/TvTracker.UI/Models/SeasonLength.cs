namespace TvTracker.UI.Models;

/// <param name="Minutes">The season's median episode runtime.</param>
/// <param name="Counted">Enough episodes with a runtime to count in the verdict.</param>
public record SeasonLength(int Number, int Episodes, int Minutes, int TotalMinutes, bool Counted);
