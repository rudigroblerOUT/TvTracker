namespace TvTracker.UI.Models;

/// <summary>
/// Far from home: a show's main cast born outside the one country it's set in.
/// </summary>
public record ShowCastOrigins(string SetIn, int Known, IReadOnlyList<BornElsewhere> Elsewhere);
