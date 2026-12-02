namespace TvTracker.UI.Models;

/// <param name="Gifs">Null while GIFs are off.</param>
public record CommentsPage(bool HiddenUntilWatched, int TotalCount, IReadOnlyList<Comment> Comments, GifSettings? Gifs = null);
