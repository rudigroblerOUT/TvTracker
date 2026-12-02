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

/// <param name="Nameable">The caller's shows a result could name, heaviest first: what they may take out before their side is used.</param>
public record MatchStartedDto(string Token, IReadOnlyList<MatchShowDto> Nameable);
