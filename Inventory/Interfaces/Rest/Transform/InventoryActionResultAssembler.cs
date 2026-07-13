using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Inventory.Domain.Model;
using si730ebu20241d958.API.Inventory.Domain.Model.Aggregates;
using si730ebu20241d958.API.Shared.Application.Model;
using si730ebu20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730ebu20241d958.API.Shared.Resources.Errors;

namespace si730ebu20241d958.API.Inventory.Interfaces.Rest.Transform;

/// <summary>Converts Thing operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class InventoryActionResultAssembler
{
    private static int ToStatusCode(InventoryError error) => error switch
    {
        InventoryError.ThingNotFound => StatusCodes.Status404NotFound,
        InventoryError.DuplicateSerialNumber => StatusCodes.Status409Conflict,
        InventoryError.InvalidMaximumTemperatureThreshold => StatusCodes.Status400BadRequest,
        InventoryError.InvalidMinimumHumidityThreshold => StatusCodes.Status400BadRequest,
        InventoryError.InvalidModel => StatusCodes.Status400BadRequest,
        InventoryError.OperationCancelled => StatusCodes.Status409Conflict,
        InventoryError.DatabaseError => StatusCodes.Status500InternalServerError,
        InventoryError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a Thing operation result to an action result.</summary>
    public static IActionResult ToActionResultFromCreateThingResult(
        ControllerBase controller,
        Result<Thing> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Thing, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((InventoryError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }
}
