using System.Net.Mime;
using LetPot.Platform.u20241d958.Allocation.Application.QueryServices;
using LetPot.Platform.u20241d958.Allocation.Domain.Model.Queries;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Rest.Resources;
using LetPot.Platform.u20241d958.Allocation.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace LetPot.Platform.u20241d958.Allocation.Interfaces.Rest;

/// <summary>REST controller for Pots endpoints.</summary>
/// <remarks>Kevin Lopez</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Pot Endpoints.")]
public class PotsController(IPotQueryService potQueryService) : ControllerBase
{
    /// <summary>Gets all pots.</summary>
    [HttpGet]
    [SwaggerOperation("Get All Pots", "Gets all currently stored pots.", OperationId = "GetAllPots")]
    [SwaggerResponse(200, "The pots were found and returned.", typeof(IEnumerable<PotResource>))]
    public async Task<IActionResult> GetAllPots(CancellationToken cancellationToken)
    {
        var pots = await potQueryService.Handle(new GetAllPotsQuery(), cancellationToken);
        var resources = pots.Select(PotResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
}
