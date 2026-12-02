namespace TvTracker.UI.Models;

/// <param name="Locked">The reader hasn't watched the episode, so there are no counts to show.</param>
public record EpisodeCharacterVotes(bool Locked, int Total, IReadOnlyList<CharacterVoteCount> Counts, Guid? Mine);
