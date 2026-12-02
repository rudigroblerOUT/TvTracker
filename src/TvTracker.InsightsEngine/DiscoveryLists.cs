namespace TvTracker.InsightsEngine;

/// <summary>
/// The discovery lists Analytics keeps, by their API names.
/// </summary>
public static partial class DiscoveryLists
{
    /// <summary>
    /// Highly rated shows that aren't among the most popular, and that few of our users follow yet.
    /// </summary>
    public const string HiddenGems = "hidden-gems";

    /// <summary>
    /// Well-rated shows whose episodes vary least.
    /// </summary>
    public const string MostConsistent = "most-consistent";

    /// <summary>
    /// Well-rated shows whose episodes vary most.
    /// </summary>
    public const string Rollercoasters = "rollercoasters";

    /// <summary>
    /// Season finales, ranked like top episodes.
    /// </summary>
    public const string BestFinales = "best-finales";

    /// <summary>
    /// Shows tagged <see cref="ShowTags.Bingeable"/>, best rated first.
    /// </summary>
    public const string Bingeable = "bingeable";

    /// <summary>
    /// Shows tagged <see cref="ShowTags.WeekendBinge"/>, best rated first.
    /// </summary>
    public const string WeekendBinges = "weekend-binges";

    /// <summary>
    /// Shows tagged <see cref="ShowTags.FanFavorite"/>: our users' favourites first, then the provider's.
    /// </summary>
    public const string FanFavorites = "fan-favorites";

    /// <summary>
    /// Well-rated slow starters (<see cref="GetsGoodTurn"/>) that get much better, most popular first.
    /// </summary>
    public const string WorthTheWait = "worth-the-wait";

    /// <summary>
    /// Well-rated ended shows that stick the landing (<see cref="LandingVerdicts.Sticks"/>), most popular first.
    /// </summary>
    public const string GreatEndings = "great-endings";

    /// <summary>
    /// Shows by their <see cref="WorthIt"/> score, most popular first among equals.
    /// </summary>
    public const string WorthYourTime = "worth-your-time";

    public static readonly IReadOnlyList<string> All =
        [HiddenGems, MostConsistent, Rollercoasters, BestFinales, Bingeable, WeekendBinges, FanFavorites, WorthTheWait, GreatEndings,
            WorthYourTime];
}
