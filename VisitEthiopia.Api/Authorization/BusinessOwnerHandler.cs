using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using VisitEthiopia.Api.Models;

namespace VisitEthiopia.Api.Authorization;

public class BusinessOwnerRequirement : IAuthorizationRequirement { }

public class BusinessOwnerHandler : AuthorizationHandler<BusinessOwnerRequirement, BusinessListing>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        BusinessOwnerRequirement requirement,
        BusinessListing resource)
    {
        var sub = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(sub, out var userId) && resource.OwnerId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}