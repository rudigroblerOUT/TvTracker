namespace TvTracker.InsightsEngine;

public static class LandingVerdicts
{
    /// <summary>
    /// A strong finale, and a final season that holds up.
    /// </summary>
    public const string Sticks = "sticks";

    /// <summary>
    /// A strong finale after one of its weakest seasons (The Office).
    /// </summary>
    public const string GreatFinale = "great-finale";

    /// <summary>
    /// The final season holds up, but the finale rates well below the show (Seinfeld).
    /// </summary>
    public const string FinaleLetsDown = "finale-lets-down";

    /// <summary>
    /// A weak finale at the end of one of its weakest seasons (Game of Thrones, Dexter).
    /// </summary>
    public const string Fizzles = "fizzles";

    /// <summary>
    /// Finale and final season rate about as the rest did (Breaking Bad, Friends).
    /// </summary>
    public const string AsItRan = "as-it-ran";

    /// <summary>
    /// A finale in line with the show, at the end of one of its weakest seasons.
    /// </summary>
    public const string WeakerLastSeason = "weaker-last-season";

    /// <summary>
    /// What an ending is worth on the rating's scale, and how a reason says it: one table, so the backlog and time off
    /// (Analytics.API's ShowValue) and the worth-it score weigh an ending alike. "As it ran" and no verdict are worth
    /// nothing.
    /// </summary>
    public static (double Points, string Text)? Ending(string? verdict) => verdict switch
    {
        Sticks => (0.3, "Sticks the landing"),
        GreatFinale => (0.3, "Great finale"),
        WeakerLastSeason => (-0.1, "Weaker last season"),
        FinaleLetsDown => (-0.3, "The finale lets it down"),
        Fizzles => (-0.5, "Fizzles out at the end"),
        _ => null
    };
}
