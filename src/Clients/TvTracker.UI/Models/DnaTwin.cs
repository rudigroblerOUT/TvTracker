namespace TvTracker.UI.Models;

/// <summary>
/// A show made like another but about something else: the distinctive traits they share, and its other genres.
/// </summary>
public record DnaTwin(Guid ShowId, string Title, string? PosterUrl, double Similarity, List<string> SharedTraits, List<string> OtherGenres);
