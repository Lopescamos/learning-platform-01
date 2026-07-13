using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Observability.Domain.Model;
using si730ebu20241d958.API.Observability.Domain.Model.Aggregates;
using si730ebu20241d958.API.Shared.Application.Model;
using si730ebu20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730ebu20241d958.API.Shared.Resources.Errors;

namespace si730ebu20241d958.API.Observability.Interfaces.Rest.Transform;

/// <summary>Converts ThingState operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class ObservabilityActionResultAssembler
{
    private static int ToStatusCode(ObservabilityError error) => error switch
    {
        ObservabilityError.ThingStateNotFound => StatusCodes.Status404NotFound,
        ObservabilityError.ThingNotFound => StatusCodes.Status404NotFound,
        ObservabilityError.DuplicateThingStateAtCollectedAt => StatusCodes.Status409Conflict,
        ObservabilityError.InvalidCurrentOperationMode => StatusCodes.Status400BadRequest,
        ObservabilityError.InvalidCollectedAt => StatusCodes.Status400BadRequest,
        ObservabilityError.OperationCancelled => StatusCodes.Status409Conflict,
        ObservabilityError.DatabaseError => StatusCodes.Status500InternalServerError,
        ObservabilityError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a ThingState creation result to an action result.</summary>
    public static IActionResult ToActionResultFromCreateThingStateResult(
        ControllerBase controller,
        Result<ThingState> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<ThingState, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((ObservabilityError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
