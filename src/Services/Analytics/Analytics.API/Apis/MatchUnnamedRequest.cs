using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using Analytics.API.Services;
using Analytics.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using TvTracker;
using TvTracker.IntegrationEvents;
using TvTracker.Persistence;

namespace Analytics.API.Apis;

/// <param name="Unnamed">Shows of the caller's a result must not name.</param>
public record MatchUnnamedRequest(IReadOnlyList<Guid> Unnamed);
