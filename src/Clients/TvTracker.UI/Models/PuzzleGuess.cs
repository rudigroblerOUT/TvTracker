namespace TvTracker.UI.Models;

/// <param name="Answer">Set once the puzzle is over.</param>
public record PuzzleGuess(bool Correct, PuzzleFeedback Feedback, IReadOnlyList<PuzzleClue> Clues, PuzzleShow? Answer);
