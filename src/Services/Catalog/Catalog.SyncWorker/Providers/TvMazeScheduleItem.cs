using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

// TVmaze response shapes (only the fields the catalog uses).

internal sealed record TvMazeScheduleItem
{
    /// <summary>
    /// Set on the country schedule.
    /// </summary>
    public TvMazeShow? Show { get; init; }

    /// <summary>
    /// Set on the web (streaming) schedule.
    /// </summary>
    [JsonPropertyName("_embedded")]
    public TvMazeScheduleEmbedded? Embedded { get; init; }
}
