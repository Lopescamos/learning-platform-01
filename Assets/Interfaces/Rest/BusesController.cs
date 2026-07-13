using System.Net.Mime;
using eb12258u20241d958.API.Assets.Application.CommandServices;
using eb12258u20241d958.API.Assets.Application.QueryServices;
using eb12258u20241d958.API.Assets.Domain.Model;
using eb12258u20241d958.API.Assets.Domain.Model.Queries;
using eb12258u20241d958.API.Assets.Interfaces.Rest.Resources;
using eb12258u20241d958.API.Assets.Interfaces.Rest.Transform;
using eb12258u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;

namespace eb12258u20241d958.API.Assets.Interfaces.Rest;

/// <summary>REST controller for Buses endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Bus Endpoints.")]
public class BusesController(
    IBusCommandService busCommandService,
    IBusQueryService busQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Gets a bus by its unique identifier.</summary>
    [HttpGet("{busId:int}")]
    [SwaggerOperation("Get Bus by Id", "Gets a bus by its unique identifier.", OperationId = "GetBusById")]
    [SwaggerResponse(200, "The bus was found and returned.", typeof(BusResource))]
    [SwaggerResponse(404, "The bus was not found.")]
    public async Task<IActionResult> GetBusById(int busId, CancellationToken cancellationToken)
    {
        var bus = await busQueryService.Handle(new GetBusByIdQuery(busId), cancellationToken);
        return AssetsActionResultAssembler.ToActionResultFromGetBusByIdResult(
            this,
            bus,
            _errorLocalizer,
            _problemDetailsFactory,
            found => Ok(BusResourceFromEntityAssembler.ToResourceFromEntity(found)));
    }

    /// <summary>Registers a new bus.</summary>
    [HttpPost]
    [SwaggerOperation("Create Bus", "Registers a new bus.", OperationId = "CreateBus")]
    [SwaggerResponse(201, "The bus was created.", typeof(BusResource))]
    [SwaggerResponse(400, "Invalid bus data (bad plate format, district or seats out of range).")]
    [SwaggerResponse(409, "A bus with the same vehicle plate already exists.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateBus(
        [FromBody] CreateBusResource resource,
        CancellationToken cancellationToken)
    {
        Domain.Model.Commands.CreateBusCommand command;
        try
        {
            command = CreateBusCommandFromResourceAssembler.ToCommandFromResource(resource);
        }
        catch (ArgumentException ex)
        {
            return _problemDetailsFactory.CreateProblemDetails(
                this, StatusCodes.Status400BadRequest, AssetsError.InvalidBusData, ex.Message);
        }

        var result = await busCommandService.Handle(command, cancellationToken);

        return AssetsActionResultAssembler.ToActionResultFromCreateBusResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => CreatedAtAction(nameof(GetBusById), new { busId = created.Id },
                BusResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }
}
