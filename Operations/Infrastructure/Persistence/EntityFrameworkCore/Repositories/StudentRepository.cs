using eb12258u20241d958.API.Operations.Domain.Model.Entities;
using eb12258u20241d958.API.Operations.Domain.Repositories;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb12258u20241d958.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace eb12258u20241d958.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>EF Core repository for the Student entity.</summary>
/// <remarks>Kevin Lopez</remarks>
public class StudentRepository(AppDbContext context) : BaseRepository<Student>(context), IStudentRepository
{
}
