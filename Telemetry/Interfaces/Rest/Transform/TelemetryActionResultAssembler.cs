using LetPot.Platform.u20241d958.Shared.Application.Model;
using LetPot.Platform.u20241d958.Shared.Interfaces.Rest.ProblemDetails;
using LetPot.Platform.u20241d958.Shared.Resources.Errors;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model.Aggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Transform;

/// <summary>Converts DataRecord operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class TelemetryActionResultAssembler
{
    private static int ToStatusCode(TelemetryError error) => error switch
    {
        TelemetryError.PotNotFound => StatusCodes.Status404NotFound,
        TelemetryError.InvalidMacAddress => StatusCodes.Status400BadRequest,
        TelemetryError.InvalidTargetHumidityLevel => StatusCodes.Status400BadRequest,
        TelemetryError.InvalidHumidityLevel => StatusCodes.Status400BadRequest,
        TelemetryError.InvalidEmittedAt => StatusCodes.Status400BadRequest,
        TelemetryError.OperationCancelled => StatusCodes.Status409Conflict,
        TelemetryError.DatabaseError => StatusCodes.Status500InternalServerError,
        TelemetryError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create DataRecord result to an action result.</summary>
    /// <param name="controller">The calling controller.</param>
    /// <param name="result">The operation result.</param>
    /// <param name="errorLocalizer">Localizer for error messages.</param>
    /// <param name="problemDetailsFactory">Factory for problem details responses.</param>
    /// <param name="successAction">Action executed on success.</param>
    /// <returns>An <see cref="IActionResult"/>.</returns>
    public static IActionResult ToActionResultFromCreateDataRecordResult(
        ControllerBase controller,
        Result<DataRecord> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<DataRecord, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((TelemetryError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
