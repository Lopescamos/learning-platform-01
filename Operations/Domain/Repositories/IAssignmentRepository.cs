using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Shared.Domain.Repositories;

namespace eb12258u20241d958.API.Operations.Domain.Repositories;

/// <summary>Repository contract for the Assignment aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IAssignmentRepository : IBaseRepository<Assignment>
{
    /// <summary>Determines whether an assignment already exists for the given student.</summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the student is already assigned.</returns>
    Task<bool> ExistsByStudentIdAsync(int studentId, CancellationToken cancellationToken);

    /// <summary>Counts the assignments currently registered for a bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of assignments for the bus.</returns>
    Task<int> CountByBusIdAsync(int busId, CancellationToken cancellationToken);

    /// <summary>
    ///     Determines whether a student sharing the given parent is already assigned to a different bus.
    /// </summary>
    /// <param name="parentId">The parent identifier.</param>
    /// <param name="busId">The target bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a sibling is assigned to a different bus.</returns>
    Task<bool> ExistsSiblingOnDifferentBusAsync(int parentId, int busId, CancellationToken cancellationToken);
}
