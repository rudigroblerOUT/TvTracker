namespace TvTracker.UI.Models;

/// <param name="Others">Programs from configuration and the test network's catch-all, which Settings can't change.</param>
/// <param name="TestNetwork">Whether the test network runs here, so test programs work.</param>
/// <param name="PostbackUrl">What a network calls to report a sale, with {name} for the program's.</param>
public record AffiliatePrograms(IReadOnlyList<AffiliateProgramSettings> Programs, IReadOnlyList<AffiliateProgramInfo> Others, bool TestNetwork,
    string PostbackUrl);
