namespace TvTracker.UI.Models;

/// <param name="AfterWrong">How many wrong guesses unlock it.</param>
public record PuzzleClue(string Key, int AfterWrong, string Text);
