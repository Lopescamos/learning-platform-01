using System.Globalization;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Commands;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.ValueObjects;
using LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Resources;

namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Transform;

/// <summary>Converts a <see cref="CreateDataRecordResource"/> into a <see cref="CreateDataRecordCommand"/>.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class CreateDataRecordCommandFromResourceAssembler
{
    private const string EmittedAtFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Maps the resource to a command, parsing string values.</summary>
    /// <param name="resource">The incoming resource.</param>
    /// <returns>The mapped command.</returns>
    /// <exception cref="ArgumentException">Thrown when a string value cannot be parsed.</exception>
    public static CreateDataRecordCommand ToCommandFromResource(CreateDataRecordResource resource)
    {
        if (resource == null)
            throw new ArgumentNullException(nameof(resource));

        if (!Enum.TryParse<EOperationMode>(resource.OperationMode, true, out var operationMode))
            throw new ArgumentException($"Invalid operation mode: '{resource.OperationMode}'.");

        if (!Enum.TryParse<EOperationPhase>(resource.OperationPhase, true, out var operationPhase))
            throw new ArgumentException($"Invalid operation phase: '{resource.OperationPhase}'.");

        if (!DateTime.TryParseExact(resource.EmittedAt, EmittedAtFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var emittedAt))
            throw new ArgumentException(
                $"Invalid emittedAt format. Expected '{EmittedAtFormat}'. Provided: '{resource.EmittedAt}'.");

        return new CreateDataRecordCommand(
            resource.PotMacAddress,
            operationMode,
            resource.TargetHumidityLevel,
            resource.CurrentHumidityLevel,
            operationPhase,
            emittedAt);
    }
}
