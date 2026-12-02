namespace TvTracker.UI.Models;

/// <param name="Shows">How many of their shows lean this way, of Of with the trait.</param>
public record SignatureTrait(string Key, string Label, int Shows, int Of);
