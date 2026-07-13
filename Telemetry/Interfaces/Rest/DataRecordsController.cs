using System.Net.Mime;
using LetPot.Platform.u20241d958.Shared.Interfaces.Rest.ProblemDetails;
using LetPot.Platform.u20241d958.Shared.Resources.Errors;
using LetPot.Platform.u20241d958.Telemetry.Application.CommandServices;
using LetPot.Platform.u20241d958.Telemetry.Domain.Model;
using LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Resources;
using LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Swashbuckle.AspNetCore.Annotations;

namespace LetPot.Platform.u20241d958.Telemetry.Interfaces.Rest;

/// <summary>REST controller for DataRecords endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Data Record Endpoints.")]
public class DataRecordsController(
    IDataRecordCommandService dataRecordCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer = errorLocalizer;
    private readonly ProblemDetailsFactory _problemDetailsFactory = problemDetailsFactory;

    /// <summary>Registers a new data record.</summary>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create Data Record",
        Description = "Registers a new data record in the LetPot Operation Data System.",
        OperationId = "CreateDataRecord")]
    [SwaggerResponse(201, "The data record was created.", typeof(DataRecordResource))]
    [SwaggerResponse(400, "Invalid data record data (e.g., bad format or humidity out of range).")]
    [SwaggerResponse(404, "The referenced pot was not found.")]
    [SwaggerResponse(500, "Internal server error.")]
    public async Task<IActionResult> CreateDataRecord(
        [FromBody] CreateDataRecordResource resource,
        CancellationToken cancellationToken)
    {
        Domain.Model.Commands.CreateDataRecordCommand command;
        try
        {
            command = CreateDataRecordCommandFromResourceAssembler.ToCommandFromResource(resource);
        }
        catch (ArgumentException ex)
        {
            return _problemDetailsFactory.CreateProblemDetails(
                this, StatusCodes.Status400BadRequest, TelemetryError.InvalidEmittedAt, ex.Message);
        }

        var result = await dataRecordCommandService.Handle(command, cancellationToken);

        return TelemetryActionResultAssembler.ToActionResultFromCreateDataRecordResult(
            this,
            result,
            _errorLocalizer,
            _problemDetailsFactory,
            created => Created(
                $"api/v1/data-records/{created.Id}",
                DataRecordResourceFromEntityAssembler.ToResourceFromEntity(created)));
    }
}
