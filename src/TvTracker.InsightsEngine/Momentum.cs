namespace TvTracker.InsightsEngine;

/// <param name="Followers">Our users following the show now.</param>
/// <param name="NewFollowsByWeek">Follows started in each of the last eight weeks, oldest first.</param>
/// <param name="RecentFollows">Follows started in the last four weeks.</param>
/// <param name="PreviousFollows">Follows started in the four weeks before that.</param>
public record Momentum(int Followers, IReadOnlyList<int> NewFollowsByWeek, int RecentFollows, int PreviousFollows);
