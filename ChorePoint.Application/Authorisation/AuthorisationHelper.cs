using ChorePoint.Domain.Exceptions;

namespace ChorePoint.Application.Authorisation;

public static class AuthorisationHelper
{
    public static void EnsureAssignedKidIdsAreValid(IReadOnlyList<int> resourceParentIds, IReadOnlyList<int> assignedKidIds)
    {
        if (resourceParentIds.Count != assignedKidIds.Count)
        {
            throw new NotFoundException("One or multiple of the assigned kid IDs does not exist");
        }
    }

    public static void EnsureOwnershipOfResource(int resourceId, int contextId)
    {
        if (resourceId != contextId)
        {
            ThrowUnauthorizedAccessException(contextId);
        }
    }

    public static void EnsureOwnershipOfAllResources(IReadOnlyList<int> resourceIds, int contextId)
    {
        if (resourceIds.Any(resourceId => resourceId != contextId))
        {
            ThrowUnauthorizedAccessException(contextId);
        }
    }

    public static void EnsureOwnershipOfResourceUsingJunctionEntities(IReadOnlyList<int> resourceIds, int contextId)
    {
        if (resourceIds.All(resourceId => resourceId != contextId))
        {
            ThrowUnauthorizedAccessException(contextId);
        }
    }

    private static void ThrowUnauthorizedAccessException(int contextId)
    {
        throw new UnauthorizedAccessException($"Attempted unauthorised access of resources by parent/kid with ID [{contextId}]");
    }
}
