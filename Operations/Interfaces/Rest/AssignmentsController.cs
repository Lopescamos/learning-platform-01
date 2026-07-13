using System.Net.Mime;
using eb12258u20241d958.API.Operations.Application.CommandServices;
using eb12258u20241d958.API.Operations.Interfaces.Rest.Resources;
using eb12258u20241d958.API.Operations.Interfaces.Rest.Transform;
using eb12258u20241d958.API.Shared.Interfaces.Rest.ProblemDetails;
using eb12258u20241d958.API.Shared.Resources.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;

namespace eb12258u20241d958.API.Operations.Interfaces.Rest;

/// <summary>REST controller for the assignments of a bus.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/buses/{busId:int}/assignments")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Assignment Endpoints for a Bus.")]
public class AssignmentsController(
    IAssignmentCommandService assignmentCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Registers a new assignment for the bus in the path.</summary>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create Assignment",
        Description = "Registers a new assignment of a student to the bus provided in the path.",
        OperationId = "CreateAssignment")]
    [SwaggerResponse(201, "The assignment was created.", typeof(AssignmentResource))]
    [SwaggerResponse(404, "The student or the referenced bus was not found.")]
    [SwaggerResponse(409, "The assignment violates a business rule (duplicate, sibling bus or capacity).")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateAssignment(
        int busId,
        [FromBody] CreateAssignmentResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateAssignmentCommandFromResourceAssembler.ToCommandFromResource(busId, resource);
        var result = await assignmentCommandService.Handle(command, cancellationToken);

        return OperationsActionResultAssembler.ToActionResultFromCreateAssignmentResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => Created(
                $"api/v1/buses/{created.BusId}/assignments/{created.Id}",
                AssignmentResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }
}
