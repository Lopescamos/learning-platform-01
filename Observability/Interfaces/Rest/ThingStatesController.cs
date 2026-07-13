using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using si730ebu20241d958.API.Observability.Application.CommandServices;
using si730ebu20241d958.API.Observability.Interfaces.Rest.Resources;
using si730ebu20241d958.API.Observability.Interfaces.Rest.Transform;
using si730ebu20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using si730ebu20241d958.API.Shared.Resources.Errors;
using Swashbuckle.AspNetCore.Annotations;

namespace si730ebu20241d958.API.Observability.Interfaces.Rest;

/// <summary>REST controller for ThingStates endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/thing-states")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available ThingState Endpoints.")]
public class ThingStatesController(
    IThingStateCommandService thingStateCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Registers a new ThingState reported by an IoT device.</summary>
    [HttpPost]
    [SwaggerOperation("Create ThingState", "Registers a new ThingState.", OperationId = "CreateThingState")]
    [SwaggerResponse(201, "The thing state was created.", typeof(ThingStateResource))]
    [SwaggerResponse(400, "Invalid thing state data.")]
    [SwaggerResponse(404, "The referenced Thing was not found.")]
    [SwaggerResponse(409, "A thing state already exists for that serial number and collectedAt.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateThingState(
        [FromBody] CreateThingStateResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateThingStateCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await thingStateCommandService.Handle(command, cancellationToken);

        return ObservabilityActionResultAssembler.ToActionResultFromCreateThingStateResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => Created(
                $"api/v1/thing-states/{created.Id}",
                ThingStateResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }
}
