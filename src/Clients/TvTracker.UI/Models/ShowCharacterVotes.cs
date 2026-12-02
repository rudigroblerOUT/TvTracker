namespace TvTracker.UI.Models;

public record ShowCharacterVotes(int Total, IReadOnlyList<CharacterVoteCount> Top);
