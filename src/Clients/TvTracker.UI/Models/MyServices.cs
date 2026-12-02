namespace TvTracker.UI.Models;

/// <param name="Allowed">Whether the user's plan lets them keep services.</param>
public record MyServices(string Plan, bool Allowed, IReadOnlyList<string> Services);
