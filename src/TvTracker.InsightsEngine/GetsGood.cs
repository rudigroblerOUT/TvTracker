namespace TvTracker.InsightsEngine;

/// <summary>
/// When a show gets good, from the provider's episode ratings over its opening run. Null when the ratings say nothing
/// clear: too few, a mild start, or no lasting turn.
/// </summary>
/// <param name="FromTheStart">Its first episodes already rate as well as the rest of its opening run.</param>
/// <param name="Opening">Its first three rated episodes' average.</param>
/// <param name="Settled">The median of its opening run (its first 40 rated episodes): the level it settles at.</param>
/// <param name="Turn">The episode where it reaches that level and stays there; null when it's good from the start.</param>
public record GetsGood(bool FromTheStart, double Opening, double Settled, GetsGoodTurn? Turn);
