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

/// <param name="Picks">The shows the guest picked, for offering as follows.</param>
public record MatchClaimedDto(MatchViewDto Match, IReadOnlyList<MatchShowDto> Picks);
