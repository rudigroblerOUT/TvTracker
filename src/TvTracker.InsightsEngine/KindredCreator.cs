namespace TvTracker.InsightsEngine;

/// <param name="SharedTraits">Signature traits both creators have.</param>
/// <param name="ShowTitles">Their shows, most popular first.</param>
public record KindredCreator(Guid PersonId, string Name, double Similarity, IReadOnlyList<string> SharedTraits, IReadOnlyList<string> ShowTitles);
