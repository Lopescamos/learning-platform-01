namespace eb12258u20241d958.API.Shared.Domain.Repositories;

/// <summary>Base repository interface for all repositories.</summary>
/// <typeparam name="TEntity">The entity type for the repository.</typeparam>
/// <remarks>Kevin Lopez</remarks>
public interface IBaseRepository<TEntity>
{
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default);
}
