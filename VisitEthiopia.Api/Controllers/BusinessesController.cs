using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisitEthiopia.Api.Dtos;
using VisitEthiopia.Api.Models;
using VisitEthiopia.Api.Services;

namespace VisitEthiopia.Api.Controllers;

[ApiController]
[Route("api/v1/businesses")]
[Tags("Businesses")]
[Authorize]
public class BusinessesController : ControllerBase
{
    private readonly IBusinessService _businessService;
    private readonly IAuthorizationService _authorizationService;

    public BusinessesController(IBusinessService businessService, IAuthorizationService authorizationService)
    {
        _businessService = businessService;
        _authorizationService = authorizationService;
    }

    /// <summary>Creates a Restaurant or Hotel listing (starts as PendingPayment).</summary>
    [HttpPost]
    [Authorize(Roles = "BusinessOwner")]
    [ProducesResponseType(typeof(BusinessListingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<BusinessListingDto> Create([FromBody] CreateBusinessRequest request)
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(sub, out var ownerId)) return Unauthorized();

        var created = _businessService.Create(ownerId, request);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    /// <summary>Simulates payment checkout to activate a business listing (owning BusinessOwner only).</summary>
    [HttpPost("{id:int}/checkout")]
    [Authorize(Roles = "BusinessOwner")]
    [ProducesResponseType(typeof(CheckoutResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CheckoutResponse>> Checkout(int id)
    {
        var entity = _businessService.GetEntity(id);
        if (entity is null) return NotFound();

        var auth = await _authorizationService.AuthorizeAsync(User, entity, "CanManageBusiness");
        if (!auth.Succeeded) return Forbid();

        var result = _businessService.ActivateSubscription(id);
        return Ok(result);
    }

    /// <summary>Finds active paid hotels and restaurants near a visitor's live GPS coordinates.</summary>
    [HttpGet("nearby")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(NearbyBusinessesResponse), StatusCodes.Status200OK)]
    public ActionResult<NearbyBusinessesResponse> GetNearby(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] double radiusKm = 25,
        [FromQuery] BusinessType? type = null)
    {
        return Ok(_businessService.FindNearby("Visitor Location", lat, lng, radiusKm, type));
    }
}