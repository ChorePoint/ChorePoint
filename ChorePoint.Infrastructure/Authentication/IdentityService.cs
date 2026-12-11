using System.Security.Claims;

using ChorePoint.Contracts.Interfaces;

using Microsoft.AspNetCore.Http;

namespace ChorePoint.Infrastructure.Authentication;

public class IdentityService(IHttpContextAccessor contextAccessor) : IIdentityService
{
    private const string ParentUnauthorisedMessage = "Current user is not authorised";
    private const string KidUnauthorisedMessage = "Current user is not authorised as a kid";

    public bool IsParent()
    {
        return GetUser()?.IsInRole(AuthenticationConstants.ParentRole)
               ?? throw new UnauthorizedAccessException(ParentUnauthorisedMessage);
    }

    public bool IsKid()
    {
        return GetUser()?.IsInRole(AuthenticationConstants.KidRole)
               ?? throw new UnauthorizedAccessException(KidUnauthorisedMessage);
    }

    public int GetParentId()
    {
        var parentId = GetUserId(ClaimTypes.NameIdentifier);
        if (parentId is null)
        {
            throw new UnauthorizedAccessException(ParentUnauthorisedMessage);
        }

        return int.Parse(parentId);
    }

    public int GetKidId()
    {
        var kidId = GetUserId(ClaimTypes.UserData);
        if (kidId is null)
        {
            throw new UnauthorizedAccessException(KidUnauthorisedMessage);
        }

        return int.Parse(kidId);
    }

    private string? GetUserId(string claimType)
    {
        return GetUser()?.FindFirst(claimType)?.Value;
    }

    private ClaimsPrincipal? GetUser()
    {
        return contextAccessor.HttpContext?.User;
    }
}
