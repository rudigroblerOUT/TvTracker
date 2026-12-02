namespace TvTracker.UI.Models;

/// <summary>
/// TV characters who share a first name, and how common it is.
/// </summary>
/// <param name="Rank">Its place among all first names; null when no character has it.</param>
/// <param name="Surnames">Characters with it as their last name.</param>
public record NameReport(string Name, int Count, int? Rank, IReadOnlyList<NamedCharacter> Characters, IReadOnlyList<NamedCharacter> Surnames,
    IReadOnlyList<NameDecade> Decades);
