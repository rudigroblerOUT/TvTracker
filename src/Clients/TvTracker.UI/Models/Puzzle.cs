namespace TvTracker.UI.Models;

/// <summary>
/// Guess the show: today's puzzle, without its answer.
/// </summary>
public record Puzzle(int Number, DateOnly Date, int MaxGuesses, IReadOnlyList<PuzzleClue> Clues);
