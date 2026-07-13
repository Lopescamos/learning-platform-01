using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Inventory.Domain.Model.ValueObjects;
using si730ebu20241d958.API.Inventory.Interfaces.Acl;
using si730ebu20241d958.API.Observability.Application.CommandServices;
using si730ebu20241d958.API.Observability.Domain.Model;
using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Observability.Domain.Model.Commands;
using si730ebu20241d958.API.Observability.Domain.Repositories;
using si730ebu20241d958.API.Shared.Application.Model;
using si730ebu20241d958.API.Shared.Domain.Repositories;
using si730ebu20241d958.API.Shared.Resources.Errors;

namespace si730ebu20241d958.API.Observability.Application.Internal.CommandServices;

/// <summary>Implementation of the ThingState command service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class ThingStateCommandService(
    IThingStateRepository thingStateRepository,
    IInventoryContextFacade inventoryContextFacade,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer) : IThingStateCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<ThingState>> Handle(CreateThingStateCommand command, CancellationToken cancellationToken)
    {
        // Business rule: thingSerialNumber must correspond to an existing Thing (via ACL to Inventory)
        var thingExists = await inventoryContextFacade.ExistsThingBySerialNumber(command.ThingSerialNumber, cancellationToken);
        if (!thingExists)
            return Result<ThingState>.Failure(ObservabilityError.ThingNotFound,
                _localizer[nameof(ObservabilityError.ThingNotFound)]);

        // Business rule: no duplicate ThingState for same serial number + collectedAt
        if (await thingStateRepository.ExistsByThingSerialNumberAndCollectedAtAsync(
                command.ThingSerialNumber, command.CollectedAt, cancellationToken))
            return Result<ThingState>.Failure(ObservabilityError.DuplicateThingStateAtCollectedAt,
                _localizer[nameof(ObservabilityError.DuplicateThingStateAtCollectedAt)]);

        ThingState thingState;
        try
        {
            thingState = new ThingState(command);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return Result<ThingState>.Failure(ObservabilityError.InvalidCurrentOperationMode, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result<ThingState>.Failure(ObservabilityError.InvalidCollectedAt, ex.Message);
        }

        try
        {
            await thingStateRepository.AddAsync(thingState, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            // Update the referenced Thing's operationMode via ACL
            await inventoryContextFacade.UpdateThingOperationMode(
                command.ThingSerialNumber,
                (EOperationMode)command.CurrentOperationMode,
                cancellationToken);

            return Result<ThingState>.Success(thingState);
        }
        catch (OperationCanceledException)
        {
            return Result<ThingState>.Failure(ObservabilityError.OperationCancelled,
                _localizer[nameof(ObservabilityError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<ThingState>.Failure(ObservabilityError.DatabaseError,
                _localizer[nameof(ObservabilityError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<ThingState>.Failure(ObservabilityError.InternalServerError,
                _localizer[nameof(ObservabilityError.InternalServerError)]);
        }
    }
}
