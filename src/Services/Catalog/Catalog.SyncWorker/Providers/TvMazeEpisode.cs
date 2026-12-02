using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

internal sealed record TvMazeEpisode(int Id, string? Name, int? Season, int? Number, DateTimeOffset? Airstamp, int? Runtime, string? Summary, TvMazeRating? Rating);
