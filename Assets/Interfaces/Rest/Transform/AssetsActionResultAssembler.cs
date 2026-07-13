using eb12258u20241d958.API.Assets.Domain.Model;
using eb12258u20241d958.API.Assets.Domain.Model.Aggregates;
using eb12258u20241d958.API.Shared.Application.Model;
using eb12258u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace eb12258u20241d958.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts Bus operation results into HTTP action results.</summary>
/// <remarks>Kevin Lopez</remarks>
public static class AssetsActionResultAssembler
{
    private static int ToStatusCode(AssetsError error) => error switch
    {
        AssetsError.DuplicateVehiclePlate => StatusCodes.Status409Conflict,
        AssetsError.InvalidBusData => StatusCodes.Status400BadRequest,
        AssetsError.BusNotFound => StatusCodes.Status404NotFound,
        AssetsError.OperationCancelled => StatusCodes.Status409Conflict,
        AssetsError.DatabaseError => StatusCodes.Status500InternalServerError,
        AssetsError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    /// <summary>Converts a create Bus result to an action result.</summary>
    public static IActionResult ToActionResultFromCreateBusResult(
        ControllerBase controller,
        Result<Bus> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Bus, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var statusCode = ToStatusCode((AssetsError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(controller, statusCode, result.Error, result.Message);
    }

    /// <summary>Converts a get Bus by id result to an action result.</summary>
    public static IActionResult ToActionResultFromGetBusByIdResult(
        ControllerBase controller,
        Bus? bus,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Bus, IActionResult> successAction)
    {
        if (bus is null)
            return problemDetailsFactory.CreateProblemDetails(
                controller,
                ToStatusCode(AssetsError.BusNotFound),
                AssetsError.BusNotFound,
                errorLocalizer[nameof(AssetsError.BusNotFound)]);
        return successAction(bus);
    }
}
