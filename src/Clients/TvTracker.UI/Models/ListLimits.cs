namespace TvTracker.UI.Models;

/// <summary>
/// What the caller's plan allows for lists, as Tracking enforces it.
/// </summary>
/// <param name="MaxLists">Lists the plan allows; null for no plan limit.</param>
/// <param name="Lists">Lists they have; can be over MaxLists when made before the limits.</param>
/// <param name="Enforced">False while the plans flag is off: no limits.</param>
public record ListLimits(string Plan, int? MaxLists, bool ShareLists, int Lists, bool Enforced)
{
    public bool AtLimit => Enforced && MaxLists is { } max && Lists >= max;
    public bool CanShare => !Enforced || ShareLists;
}
