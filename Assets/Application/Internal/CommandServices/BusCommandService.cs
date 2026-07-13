using eb12258u20241d958.API.Assets.Application.CommandServices;
using eb12258u20241d958.API.Assets.Domain.Model;
using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Assets.Domain.Model.Commands;
using eb12258u20241d958.API.Assets.Domain.Repositories;
using eb12258u20241d958.API.Shared.Application.Model;
using eb12258u20241d958.API.Shared.Domain.Repositories;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace eb12258u20241d958.API.Assets.Application.Internal.CommandServices;

/// <summary>Implementation of the Bus command service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class BusCommandService(
    IBusRepository busRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer)
    : IBusCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<Bus>> Handle(CreateBusCommand command, CancellationToken cancellationToken)
    {
        Bus bus;
        try
        {
            // Value object and aggregate constructors validate plate format, district and total seats
            bus = new Bus(command);
        }
        catch (ArgumentException ex)
        {
            return Result<Bus>.Failure(AssetsError.InvalidBusData, ex.Message);
        }

        // Business rule: vehiclePlate must be unique
        if (await busRepository.ExistsByVehiclePlateAsync(bus.VehiclePlate.Value, cancellationToken))
            return Result<Bus>.Failure(AssetsError.DuplicateVehiclePlate,
                _localizer[nameof(AssetsError.DuplicateVehiclePlate), bus.VehiclePlate.Value]);

        try
        {
            await busRepository.AddAsync(bus, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Bus>.Success(bus);
        }
        catch (OperationCanceledException)
        {
            return Result<Bus>.Failure(AssetsError.OperationCancelled,
                _localizer[nameof(AssetsError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Bus>.Failure(AssetsError.DatabaseError,
                _localizer[nameof(AssetsError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Bus>.Failure(AssetsError.InternalServerError,
                _localizer[nameof(AssetsError.InternalServerError)]);
        }
    }
}
