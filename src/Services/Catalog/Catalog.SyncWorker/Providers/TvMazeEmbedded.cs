using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

internal sealed record TvMazeEmbedded
{
    public List<TvMazeEpisode> Episodes { get; init; } = [];
    public List<TvMazeSeason> Seasons { get; init; } = [];
    public List<TvMazeCastCredit> Cast { get; init; } = [];
    public List<TvMazeShowImage> Images { get; init; } = [];

    /// <summary>
    /// Set when these were fetched separately and TVmaze failed them (not part of TVmaze's JSON).
    /// </summary>
    [JsonIgnore] public bool CastMissing { get; init; }
    [JsonIgnore] public bool ImagesMissing { get; init; }
}
