namespace TvTracker.UI.Models;

/// <summary>
/// A creator's style from their shows' DNA; see Analytics' CreatorFingerprint.
/// </summary>
public record CreatorFingerprint(Guid PersonId, string Name, DateTime ComputedAtUtc, List<FingerprintShow> Shows,
    Dictionary<string, double> Traits, List<SignatureTrait> Signature, List<string> Range, List<FingerprintMatch> MadeThisWay,
    List<KindredCreator> Kindred);
