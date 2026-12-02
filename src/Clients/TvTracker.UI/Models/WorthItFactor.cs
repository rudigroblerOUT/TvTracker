namespace TvTracker.UI.Models;

/// <param name="Key">"start", "decline", "ending" or "consistency".</param>
/// <param name="Points">What it adds to the rating; negative takes away.</param>
public record WorthItFactor(string Key, double Points, string Text);
