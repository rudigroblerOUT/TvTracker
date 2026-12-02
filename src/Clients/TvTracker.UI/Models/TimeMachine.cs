namespace TvTracker.UI.Models;

/// <summary>
/// A week of TV history: this week in every past year (EveryYear), or one date's week.
/// </summary>
public record TimeMachine(DateOnly Date, bool EveryYear, List<TimeMachineEpisode> Premieres, List<TimeMachineEpisode> Finales,
    List<TimeMachineEpisode> BestEpisodes, List<TimeMachineShow> OnAir);
