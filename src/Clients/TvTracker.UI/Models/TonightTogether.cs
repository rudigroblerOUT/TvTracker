namespace TvTracker.UI.Models;

/// <summary>
/// Tonight for two: what the user and someone they follow could watch together (see Social.API's TonightTogetherApi).
/// </summary>
public record TonightTogether(SocialPerson Person, IReadOnlyList<TonightTogetherShow> Shows, IReadOnlyList<ApartShow> Apart);
