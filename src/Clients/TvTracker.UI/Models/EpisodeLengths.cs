namespace TvTracker.UI.Models;

/// <summary>
/// How long a show's episodes run season by season.
/// </summary>
/// <param name="Verdict">"longer", "shorter" or "steady": the last counted season against the first.</param>
public record EpisodeLengths(Guid ShowId, string Verdict, int FirstMinutes, int LastMinutes, SeasonJump? Jump, IReadOnlyList<SeasonLength> Seasons);
