namespace TvTracker.UI.Models;

public record WaitingNow(DateOnly Since, int Days, DateOnly? BackOn);
