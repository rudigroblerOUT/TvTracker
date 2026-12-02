namespace TvTracker.UI.Models;

/// <summary>
/// Shows between two others (see Catalog.API's BlendApi).
/// </summary>
public record Blend(ShowSummary A, ShowSummary B, int Lean, bool Indexed, IReadOnlyList<BlendMatch> Matches, bool Loose);
