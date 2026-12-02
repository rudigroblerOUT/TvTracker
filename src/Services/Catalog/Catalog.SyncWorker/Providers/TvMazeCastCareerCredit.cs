using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

/// <summary>
/// An entry of /people/{id}/castcredits?embed=show.
/// </summary>
internal sealed record TvMazeCastCareerCredit
{
    /// <summary>
    /// Appearing as themselves (a host, a panellist, a documentary).
    /// </summary>
    public bool Self { get; init; }

    public bool Voice { get; init; }

    [JsonPropertyName("_links")]
    public TvMazeCastCareerLinks? Links { get; init; }

    [JsonPropertyName("_embedded")]
    public TvMazeCrewCareerEmbedded? Embedded { get; init; }
}
