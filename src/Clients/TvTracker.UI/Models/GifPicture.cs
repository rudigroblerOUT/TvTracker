namespace TvTracker.UI.Models;

/// <summary>
/// A GIF as GIPHY describes it to the browser. Its address is used while the page is open and never stored.
/// </summary>
public record GifPicture(string Id, string Title, string Url, int Width, int Height);
