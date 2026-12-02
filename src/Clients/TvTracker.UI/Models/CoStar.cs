namespace TvTracker.UI.Models;

public record CoStar(Guid PersonId, string Name, IReadOnlyList<PersonShow> SharedShows);
