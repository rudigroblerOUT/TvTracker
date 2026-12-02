using System.Net;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Catalog.Data;
using Microsoft.Extensions.Options;
using TvTracker.IntegrationEvents;

namespace Catalog.SyncWorker.Providers;

internal sealed record TvMazeShowImage(string? Type, bool Main, TvMazeImageResolutions? Resolutions);
