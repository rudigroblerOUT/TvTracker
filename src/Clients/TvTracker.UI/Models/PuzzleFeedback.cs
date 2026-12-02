namespace TvTracker.UI.Models;

/// <param name="Year">"same", "later" or "earlier": when the answer premiered, against the guess.</param>
/// <param name="Network">"same", "service" (same streaming service) or "different".</param>
/// <param name="Seasons">"same", "more" or "fewer": the answer's seasons, against the guess.</param>
public record PuzzleFeedback(PuzzleShow Guess, int? GuessYear, string Year, bool YearClose, string? GuessNetwork, string Network,
    IReadOnlyList<PuzzleGenre> Genres, string? GuessKind, bool SameKind, int GuessSeasons, string Seasons, bool SeasonsClose,
    string GuessStatus, bool SameStatus, IReadOnlyList<string> SharedCast);
