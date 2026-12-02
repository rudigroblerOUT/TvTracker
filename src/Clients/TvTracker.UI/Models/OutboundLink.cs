namespace TvTracker.UI.Models;

/// <summary>
/// Affiliate links: where Catalog.API says to send a where-to-watch click (the web app's <c>/go</c> redirect).
/// </summary>
public record OutboundLink(string Url, Guid ClickId, string? Program);
