namespace TvTracker.InsightsEngine;

/// <param name="Spread">Standard deviation of aired episodes' ratings (0-10 scale).</param>
/// <param name="Label">"steady", "varied" or "rollercoaster" (see <see cref="InsightRules"/>).</param>
public record Consistency(double Spread, string Label);
