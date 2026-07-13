using eb12258u20241d958.API.Shared.Domain.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Unit of work implementation that commits changes to the database context.</summary>
/// <remarks>Kevin Lopez</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
