namespace eb12258u20241d958.API.Shared.Domain.Repositories;

/// <summary>Unit of work interface used to commit changes to the database context.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IUnitOfWork
{
    Task CompleteAsync(CancellationToken cancellationToken = default);
}
