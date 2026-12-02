namespace TvTracker.UI.Models;

/// <param name="State">"open", "airing" or "scored".</param>
/// <param name="BeatModel">Scored with a model: true when the call was closer, false when the model was; null on a tie.</param>
public record SeasonCallInfo(Guid ShowId, string Title, string? PosterUrl, int SeasonNumber, double Rating, double? Model, double? Actual,
    string State, bool? BeatModel, DateTimeOffset? PremieresAtUtc);
