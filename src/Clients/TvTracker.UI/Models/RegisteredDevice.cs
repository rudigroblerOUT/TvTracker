namespace TvTracker.UI.Models;

public record RegisteredDevice(Guid Id, DevicePlatform Platform, DateTime CreatedAtUtc);
