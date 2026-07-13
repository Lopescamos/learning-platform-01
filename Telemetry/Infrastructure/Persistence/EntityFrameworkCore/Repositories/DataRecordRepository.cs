using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using LetPot.Platform.u20241d958.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Telemetry.Domain.Repositories;

namespace LetPot.Platform.u20241d958.Telemetry.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the DataRecord aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class DataRecordRepository(AppDbContext context)
    : BaseRepository<DataRecord>(context), IDataRecordRepository
{
}
