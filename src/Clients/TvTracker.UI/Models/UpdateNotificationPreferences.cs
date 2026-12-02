namespace TvTracker.UI.Models;

public record UpdateNotificationPreferences(bool NewEpisodes, bool NewSeasons, bool StatusChanges, bool PushEnabled, bool WebPushEnabled,
    bool EmailEnabled, TimeOnly? QuietHoursStart, TimeOnly? QuietHoursEnd,
    bool? WeeklyDigest = null, DayOfWeek? DigestDay = null, int? DigestHour = null, bool? SeasonVerdicts = null);
