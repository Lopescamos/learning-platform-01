using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Inventory.Application.CommandServices;
using si730ebu20241d958.API.Inventory.Application.QueryServices;
using si730ebu20241d958.API.Inventory.Domain.Model.Queries;
using si730ebu20241d958.API.Inventory.Interfaces.Rest.Resources;
using si730ebu20241d958.API.Inventory.Interfaces.Rest.Transform;
using si730ebu20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730ebu20241d958.API.Shared.Resources.Errors;
using Swashbuckle.AspNetCore.Annotations;

namespace si730ebu20241d958.API.Inventory.Interfaces.Rest;

/// <summary>REST controller for Things endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Thing Endpoints.")]
public class ThingsController(
    IThingCommandService thingCommandService,
    IThingQueryService thingQueryService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Registers a new Thing (IoT device).</summary>
    [HttpPost]
    [SwaggerOperation("Create Thing", "Registers a new IoT device (thing).", OperationId = "CreateThing")]
    [SwaggerResponse(201, "The thing was created.", typeof(ThingResource))]
    [SwaggerResponse(400, "Invalid thing data.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateThing(
        [FromBody] CreateThingResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateThingCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await thingCommandService.Handle(command, cancellationToken);

        return InventoryActionResultAssembler.ToActionResultFromCreateThingResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => CreatedAtAction(nameof(GetThingById),
                new { thingId = created.Id },
                ThingResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }

    /// <summary>Retrieves a Thing by its id.</summary>
    [HttpGet("{thingId:int}")]
    [SwaggerOperation("Get Thing By Id", "Retrieves a thing by id.", OperationId = "GetThingById")]
    [SwaggerResponse(200, "The thing was found.", typeof(ThingResource))]
    [SwaggerResponse(404, "The thing was not found.")]
    public async Task<IActionResult> GetThingById(int thingId, CancellationToken cancellationToken)
    {
        var thing = await thingQueryService.Handle(new GetThingByIdQuery(thingId), cancellationToken);
        if (thing is null) return NotFound();
        return Ok(ThingResourceFromEntityAssembler.ToResourceFromEntity(thing));
    }
}
