namespace TvTracker.UI.Models;

/// <param name="Program">Null for a service with no program: clicks it would be worth.</param>
public record AffiliateServiceRow(string Service, string? Program, int Clicks, int Conversions, decimal Revenue, string? Currency,
    decimal? EarningsPerClick, double? ConversionRate);
