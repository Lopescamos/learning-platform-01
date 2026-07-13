using Cortex.Mediator;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Acl;
using LetPot.Platform.u20241d958.Shared.Application.Model;
using LetPot.Platform.u20241d958.Shared.Domain.Model.Events;
using LetPot.Platform.u20241d958.Shared.Domain.Repositories;
using LetPot.Platform.u20241d958.Shared.Resources.Errors;
using LetPot.Platform.u20241d958.Telemetry.Application.CommandServices;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Commands;
using LetPot.Platform.u20241d958.Telemetry.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LetPot.Platform.u20241d958.Telemetry.Application.Internal.CommandServices;

/// <summary>Implementation of the DataRecord command service.</summary>
/// <remarks>Kevin Lopez</remarks>
public class DataRecordCommandService(
    IDataRecordRepository dataRecordRepository,
    IAllocationContextFacade allocationContextFacade,
    IUnitOfWork unitOfWork,
    IMediator domainEventPublisher,
    IStringLocalizer<ErrorMessages> localizer)
    : IDataRecordCommandService
{
    private readonly IStringLocalizer<ErrorMessages> _localizer = localizer;

    /// <inheritdoc />
    public async Task<Result<DataRecord>> Handle(CreateDataRecordCommand command, CancellationToken cancellationToken)
    {
        // Business rule: potMacAddress must correspond to an existing pot (via ACL to Allocation)
        var potExists = await allocationContextFacade.ExistsPotByMacAddress(command.PotMacAddress, cancellationToken);
        if (!potExists)
            return Result<DataRecord>.Failure(TelemetryError.PotNotFound,
                _localizer[nameof(TelemetryError.PotNotFound)]);

        DataRecord dataRecord;
        try
        {
            // Value object and aggregate constructors validate MAC address, humidity ranges and emittedAt
            dataRecord = new DataRecord(command);
        }
        catch (ArgumentException ex)
        {
            return Result<DataRecord>.Failure(TelemetryError.InvalidEmittedAt, ex.Message);
        }

        try
        {
            await dataRecordRepository.AddAsync(dataRecord, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            // Telemetry is responsible for emitting the integration event
            await domainEventPublisher.PublishAsync(
                new DataRecordRegisteredEvent(
                    dataRecord.MacAddress.Address,
                    dataRecord.TargetHumidityLevel.Value),
                cancellationToken);

            return Result<DataRecord>.Success(dataRecord);
        }
        catch (OperationCanceledException)
        {
            return Result<DataRecord>.Failure(TelemetryError.OperationCancelled,
                _localizer[nameof(TelemetryError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<DataRecord>.Failure(TelemetryError.DatabaseError,
                _localizer[nameof(TelemetryError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<DataRecord>.Failure(TelemetryError.InternalServerError,
                _localizer[nameof(TelemetryError.InternalServerError)]);
        }
    }
}
