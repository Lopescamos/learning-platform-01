using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Inventory.Application.CommandServices;
using si730ebu20241d958.API.Inventory.Domain.Model;
using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Inventory.Domain.Model.Commands;
using si730ebu20241d958.API.Inventory.Domain.Repositories;
using si730ebu20241d958.API.Shared.Application.Model;
using si730ebu20241d958.API.Shared.Domain.Repositories;
using si730ebu20241d958.API.Shared.Resources.Errors;

namespace si730ebu20241d958.API.Inventory.Application.Internal.CommandServices;

/// <summary>Implementation of the Thing command service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class ThingCommandService(
    IThingRepository thingRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer) : IThingCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<Thing>> Handle(CreateThingCommand command, CancellationToken cancellationToken)
    {
        Thing thing;
        try
        {
            thing = new Thing(command);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            var error = ex.ParamName?.Contains("Temperature") == true
                ? InventoryError.InvalidMaximumTemperatureThreshold
                : InventoryError.InvalidMinimumHumidityThreshold;
            return Result<Thing>.Failure(error, ex.Message);
        }
        catch (ArgumentException ex)
        {
            return Result<Thing>.Failure(InventoryError.InvalidModel, ex.Message);
        }

        try
        {
            await thingRepository.AddAsync(thing, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Thing>.Success(thing);
        }
        catch (OperationCanceledException)
        {
            return Result<Thing>.Failure(InventoryError.OperationCancelled,
                _localizer[nameof(InventoryError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Thing>.Failure(InventoryError.DatabaseError,
                _localizer[nameof(InventoryError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Thing>.Failure(InventoryError.InternalServerError,
                _localizer[nameof(InventoryError.InternalServerError)]);
        }
    }

    /// <inheritdoc />
    public async Task<Result<Thing>> Handle(UpdateThingOperationModeCommand command, CancellationToken cancellationToken)
    {
        var thing = await thingRepository.FindBySerialNumberAsync(command.SerialNumber, cancellationToken);
        if (thing is null)
            return Result<Thing>.Failure(InventoryError.ThingNotFound,
                _localizer[nameof(InventoryError.ThingNotFound)]);

        thing.UpdateOperationMode(command.OperationMode);
        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Thing>.Success(thing);
        }
        catch (DbUpdateException)
        {
            return Result<Thing>.Failure(InventoryError.DatabaseError,
                _localizer[nameof(InventoryError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Thing>.Failure(InventoryError.InternalServerError,
                _localizer[nameof(InventoryError.InternalServerError)]);
        }
    }
}
