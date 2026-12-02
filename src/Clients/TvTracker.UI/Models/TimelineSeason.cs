namespace TvTracker.UI.Models;

/// <param name="Aired">Episodes aired by now; the rest are scheduled.</param>
public record TimelineSeason(int Number, DateTimeOffset From, DateTimeOffset To, int Episodes, int Aired);
