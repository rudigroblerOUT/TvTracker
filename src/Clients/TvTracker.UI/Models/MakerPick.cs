namespace TvTracker.UI.Models;

public record MakerPick(MadeShow Show, IReadOnlyList<MakerCredit> By, double Score);
