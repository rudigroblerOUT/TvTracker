namespace TvTracker.UI.Models;

/// <summary>
/// The streaming services behind the networks, with logos and estimated prices.
/// </summary>
public record ServiceDirectory(string PricesAsOf, string PricesSource, IReadOnlyList<ServiceInfo> Services)
{
    public ServiceInfo? ForNetwork(string network) =>
        Services.FirstOrDefault(s => s.Networks.Contains(network, StringComparer.OrdinalIgnoreCase));
}
