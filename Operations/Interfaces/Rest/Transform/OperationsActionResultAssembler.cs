using eb12258u20241d958.API.Operations.Domain.Model;
using eb12258u20241d958.API.Operations.Domain.Model.Aggregates;
using eb12258u20241d958.API.Shared.Application.Model;
using eb12258u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace eb12258u20241d958.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts Assignment operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class OperationsActionResultAssembler
{
    private static int ToStatusCode(OperationsError error) => error switch
    {
        OperationsError.StudentNotFound => StatusCodes.Status404NotFound,
        OperationsError.BusNotFound => StatusCodes.Status404NotFound,
        OperationsError.StudentAlreadyAssigned => StatusCodes.Status409Conflict,
        OperationsError.SiblingOnDifferentBus => StatusCodes.Status409Conflict,
        OperationsError.BusCapacityExceeded => StatusCodes.Status409Conflict,
        OperationsError.InvalidAssignmentData => StatusCodes.Status400BadRequest,
        OperationsError.OperationCancelled => StatusCodes.Status409Conflict,
        OperationsError.DatabaseError => StatusCodes.Status500InternalServerError,
        OperationsError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create Assignment result to an action result.</summary>
    public static IActionResult ToActionResultFromCreateAssignmentResult(
        ControllerBase controller,
        Result<Assignment> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Assignment, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((OperationsError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
