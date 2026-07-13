using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Operations.Domain.Model.Entities;
using eb12258u20241d958.API.Operations.Domain.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace eb12258u20241d958.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Assignment aggregate.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AssignmentRepository(AppDbContext context) : BaseRepository<Assignment>(context), IAssignmentRepository
{
    /// <inheritdoc />
    public async Task<bool> ExistsByStudentIdAsync(int studentId, CancellationToken cancellationToken)
        => await Context.Set<Assignment>()
            .AnyAsync(a => a.StudentId == studentId, cancellationToken);

    /// <inheritdoc />
    public async Task<int> CountByBusIdAsync(int busId, CancellationToken cancellationToken)
        => await Context.Set<Assignment>()
            .CountAsync(a => a.BusId == busId, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> ExistsSiblingOnDifferentBusAsync(int parentId, int busId,
        CancellationToken cancellationToken)
        => await Context.Set<Assignment>()
            .Join(Context.Set<Student>(),
                assignment => assignment.StudentId,
                student => student.Id,
                (assignment, student) => new { assignment, student })
            .AnyAsync(x => x.student.ParentId == parentId && x.assignment.BusId != busId, cancellationToken);
}
