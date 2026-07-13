using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Operations.Domain.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace eb12258u20241d958.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>EF Core model configuration for the Operations bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Applies the Operations bounded context entity configuration.</summary>
    /// <param name="builder">The model builder instance.</param>
    public static void ApplyOperationsConfiguration(this ModelBuilder builder)
    {
        // Assignment aggregate root
        builder.Entity<Assignment>().HasKey(a => a.Id);
        builder.Entity<Assignment>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Assignment>().Property(a => a.StudentId).IsRequired();
        builder.Entity<Assignment>().Property(a => a.BusId).IsRequired();
        builder.Entity<Assignment>().Property(a => a.AssignedAt).IsRequired();

        // Student entity
        builder.Entity<Student>().HasKey(s => s.Id);
        builder.Entity<Student>().Property(s => s.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Student>().Property(s => s.FirstName).IsRequired();
        builder.Entity<Student>().Property(s => s.LastName).IsRequired();
        builder.Entity<Student>().Property(s => s.DistrictId).IsRequired();
        builder.Entity<Student>().Property(s => s.ParentId).IsRequired();
    }
}
