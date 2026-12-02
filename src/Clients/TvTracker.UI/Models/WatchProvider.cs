namespace TvTracker.UI.Models;

/// <param name="Url">The show's page on the service (on a phone the OS opens it in the service's app), else a search of
/// the service for it, else the service's site.</param>
/// <param name="Link">What <paramref name="Url"/> opens; null without one.</param>
public record WatchProvider(string ProviderName, WatchProviderType Type, string? Url, WatchLink? Link = null);
