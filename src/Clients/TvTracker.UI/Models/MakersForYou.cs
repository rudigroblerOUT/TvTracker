namespace TvTracker.UI.Models;

public record MakersForYou(int LovedShows, int MakersPending, IReadOnlyList<YourMaker> Makers, IReadOnlyList<MakerPick> New, IReadOnlyList<MakerPick> Picks);
