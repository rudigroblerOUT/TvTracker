using Catalog.Data;
using Catalog.SyncWorker.Providers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using TvTracker.EventBus;
using TvTracker.IntegrationEvents;
using TvTracker.Persistence;

namespace Catalog.SyncWorker;

public enum ImportOutcome
{
    Imported,
    AlreadyInCatalog,

    /// <summary>
    /// The provider has no show with that id.
    /// </summary>
    NotFound
}
