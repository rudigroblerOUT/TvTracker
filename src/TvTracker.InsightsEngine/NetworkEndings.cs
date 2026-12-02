namespace TvTracker.InsightsEngine;

/// <param name="Judged">Ended shows with a landing verdict (see <see cref="Landing"/>).</param>
/// <param name="Sticks">Sticks the landing, or ends on a great finale.</param>
/// <param name="AsItRan">Ends as it ran.</param>
/// <param name="Weaker">A weaker last season, or a finale that lets it down.</param>
/// <param name="Fizzles">Fizzles out.</param>
public record NetworkEndings(int Judged, int Sticks, int AsItRan, int Weaker, int Fizzles);
