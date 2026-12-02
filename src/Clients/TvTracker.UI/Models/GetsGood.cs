namespace TvTracker.UI.Models;

/// <summary>
/// When a show gets good: from the start, or at <see cref="Turn"/> after a slow start.
/// </summary>
public record GetsGood(bool FromTheStart, double Opening, double Settled, GetsGoodTurn? Turn);
