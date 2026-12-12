
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisitEthiopia.Api.Dtos;
using VisitEthiopia.Api.Models;
using VisitEthiopia.Api.Services;

namespace VisitEthiopia.Api.Controllers;

[ApiController]
[Route("api/v1/destinations")]
[Tags("Destinations")]
[Authorize]
public class DestinationsController : ControllerBase
{
    private readonly IDestinationService _destinationService;
    private readonly IBusinessService   _businessService;
 
    public DestinationsController(IDestinationService destinationService, IBusinessService   businessService)
    {
        _destinationService = destinationService;
        _businessService = businessService;
    }

    /// <summary>Returns all Ethiopian destination flags for the interactive map.</summary>
    [HttpGet("flags")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IReadOnlyList<MapFlagDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<MapFlagDto>> GetFlags([FromQuery] string? region = null)
    {
        return Ok(_destinationService.GetAllFlags(region));
    }

    /// <summary>Returns full details, photos, reviews, and AI summary when a visitor taps a flag.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(DestinationDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<DestinationDetailDto> GetById(int id)
    {
        var detail = _destinationService.GetDetail(id);
        if (detail is null)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Destination not found",
                detail: $"Destination {id} was not found.");
        }

        return Ok(detail);
    }
    /// <summary>Returns active paid hotels and restaurants grouped near this destination flag.</summary>
    [HttpGet("{id:int}/nearby")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(NearbyBusinessesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<NearbyBusinessesResponse> GetNearby(
        int id, [FromQuery] double radiusKm = 25, [FromQuery] BusinessType? type = null)
    {
        var dest = _destinationService.GetEntity(id);
        if (dest is null)
    {
        return Problem(statusCode: StatusCodes.Status404NotFound, title: "Destination not found");
    }

    return Ok(_businessService.FindNearby(dest.Name, dest.Latitude, dest.Longitude, radiusKm, type));
}
}