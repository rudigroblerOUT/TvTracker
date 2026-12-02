using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

/// <summary>
/// An entry of /people/{id}/crewcredits?embed=show.
/// </summary>
internal sealed record TvMazeCrewCareerCredit
{
    public string? Type { get; init; }

    [JsonPropertyName("_embedded")]
    public TvMazeCrewCareerEmbedded? Embedded { get; init; }
}
