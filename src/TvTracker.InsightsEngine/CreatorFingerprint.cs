namespace TvTracker.InsightsEngine;

/// <summary>
/// A creator's style, from the DNA of the shows they created or developed: the traits those shows share (their
/// signature), where the shows differ most (their range), shows by other people made the same way, and the creators
/// whose style is closest.
/// </summary>
/// <param name="Shows">Their shows with DNA, most popular first.</param>
/// <param name="Traits">Each trait averaged over their shows (only traits at least two of them have): the fingerprint itself.</param>
/// <param name="Signature">Distinctive traits most of their shows share, strongest first.</param>
/// <param name="Range">Traits where their shows sit at opposite ends, e.g. "Short episodes to hour-long episodes".</param>
public record CreatorFingerprint(
    Guid PersonId,
    string Name,
    DateTime ComputedAtUtc,
    IReadOnlyList<FingerprintShow> Shows,
    IReadOnlyDictionary<string, double> Traits,
    IReadOnlyList<SignatureTrait> Signature,
    IReadOnlyList<string> Range,
    IReadOnlyList<FingerprintMatch> MadeThisWay,
    IReadOnlyList<KindredCreator> Kindred);
