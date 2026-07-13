using eb12258u20241d958.API.Assets.Interfaces.Acl;
using eb12258u20241d958.API.Operations.Application.CommandServices;
using eb12258u20241d958.API.Operations.Domain.Model;
using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Operations.Domain.Model.Commands;
using eb12258u20241d958.API.Operations.Domain.Repositories;
using eb12258u20241d958.API.Shared.Application.Model;
using eb12258u20241d958.API.Shared.Domain.Repositories;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace eb12258u20241d958.API.Operations.Application.Internal.CommandServices;

/// <summary>Implementation of the Assignment command service, enforcing all assignment business rules.</summary>
/// <remarks>Kevin Lopez</remarks>
public class AssignmentCommandService(
    IAssignmentRepository assignmentRepository,
    IStudentRepository studentRepository,
    IAssetsContextFacade assetsContextFacade,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer)
    : IAssignmentCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<Assignment>> Handle(CreateAssignmentCommand command, CancellationToken cancellationToken)
    {
        // The student must exist (students are seeded automatically at startup)
        var student = await studentRepository.FindByIdAsync(command.StudentId, cancellationToken);
        if (student is null)
            return Result<Assignment>.Failure(OperationsError.StudentNotFound,
                _localizer[nameof(OperationsError.StudentNotFound)]);

        // The referenced bus must exist; fetch its total seats through the ACL to Assets
        var totalSeats = await assetsContextFacade.FetchTotalSeatsByBusIdAsync(command.BusId, cancellationToken);
        if (totalSeats is null)
            return Result<Assignment>.Failure(OperationsError.BusNotFound,
                _localizer[nameof(OperationsError.BusNotFound)]);

        // Business rule: a student cannot be assigned more than once
        if (await assignmentRepository.ExistsByStudentIdAsync(command.StudentId, cancellationToken))
            return Result<Assignment>.Failure(OperationsError.StudentAlreadyAssigned,
                _localizer[nameof(OperationsError.StudentAlreadyAssigned)]);

        // Business rule: students sharing the same parent must be assigned to the same bus
        if (await assignmentRepository.ExistsSiblingOnDifferentBusAsync(student.ParentId, command.BusId,
                cancellationToken))
            return Result<Assignment>.Failure(OperationsError.SiblingOnDifferentBus,
                _localizer[nameof(OperationsError.SiblingOnDifferentBus)]);

        // Business rule: assignments to a bus must not exceed its total seats
        var currentCount = await assignmentRepository.CountByBusIdAsync(command.BusId, cancellationToken);
        if (currentCount >= totalSeats.Value)
            return Result<Assignment>.Failure(OperationsError.BusCapacityExceeded,
                _localizer[nameof(OperationsError.BusCapacityExceeded)]);

        var assignment = new Assignment(command);
        try
        {
            await assignmentRepository.AddAsync(assignment, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Assignment>.Success(assignment);
        }
        catch (OperationCanceledException)
        {
            return Result<Assignment>.Failure(OperationsError.OperationCancelled,
                _localizer[nameof(OperationsError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Assignment>.Failure(OperationsError.DatabaseError,
                _localizer[nameof(OperationsError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Assignment>.Failure(OperationsError.InternalServerError,
                _localizer[nameof(OperationsError.InternalServerError)]);
        }
    }
}
