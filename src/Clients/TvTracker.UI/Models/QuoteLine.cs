namespace TvTracker.UI.Models;

/// <param name="Speaker">Null for a stage direction.</param>
public record QuoteLine(string? Speaker, string Text);
