using eb12258u20241d958.API.Operations.Domain.Model.Commands;

namespace eb12258u20241d958.API.Operations.Domain.Model.Aggregates;

/// <summary>Assignment aggregate root for the Operations bounded context.</summary>
/// <remarks>Kevin Lopez</remarks>
public partial class Assignment
{
    /// <summary>Surrogate primary key.</summary>
    public int Id { get; private set; }

    /// <summary>Identifier of the assigned student.</summary>
    public int StudentId { get; private set; }

    /// <summary>Identifier of the referenced bus.</summary>
    public int BusId { get; private set; }

    /// <summary>Timestamp when the assignment was registered.</summary>
    public DateTime AssignedAt { get; private set; }

    /// <summary>Default constructor for EF Core.</summary>
    public Assignment()
    {
    }

    /// <summary>Creates an Assignment from a <see cref="CreateAssignmentCommand"/>.</summary>
    /// <param name="command">The command containing the assignment values.</param>
    public Assignment(CreateAssignmentCommand command)
    {
        StudentId = command.StudentId;
        BusId = command.BusId;
        AssignedAt = DateTime.Now;
    }
}
