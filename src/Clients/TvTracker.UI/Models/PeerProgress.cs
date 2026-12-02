namespace TvTracker.UI.Models;

/// <summary>
/// How far someone is through a show (regular episodes).
/// </summary>
public record PeerProgress(int Watched, int Aired, EpisodeCode? Furthest, bool Finished);
