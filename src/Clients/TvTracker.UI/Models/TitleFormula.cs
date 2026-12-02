namespace TvTracker.UI.Models;

/// <summary>
/// A show's episode-title formula: the words most of its titles open with.
/// </summary>
/// <param name="Kind">"phrase", "numbered" or "article".</param>
/// <param name="Exceptions">Titles that break it, often the notable episodes.</param>
public record TitleFormula(Guid ShowId, string Kind, string Prefix, int Matching, int Titled, IReadOnlyList<FormulaTitle> Examples,
    IReadOnlyList<FormulaTitle> Exceptions);
