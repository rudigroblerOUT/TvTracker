namespace TvTracker.UI.Models;

/// <summary>
/// What the browser needs to search GIPHY and show its GIFs (Ratings.API's comments answer); see gifs.js.
/// </summary>
public record GifSettings(string ApiKey, string Rating);
