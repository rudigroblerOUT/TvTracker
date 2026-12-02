namespace TvTracker.UI.Models;

/// <summary>
/// Two connected shows and how many actors apart they are, without the chain.
/// </summary>
public record DegreesChallenge(DegreesShow From, DegreesShow To, int Degrees);
