namespace TvTracker.UI.Models;

public record RegisterDevice(DevicePlatform Platform, string Token, string? P256dh, string? Auth);
