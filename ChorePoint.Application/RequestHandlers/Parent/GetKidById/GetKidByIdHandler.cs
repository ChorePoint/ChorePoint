using ChorePoint.Application.Authorisation;
using ChorePoint.Application.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

namespace ChorePoint.Application.RequestHandlers.Parent.GetKidById;

public class GetKidByIdHandler(IAppDbContext context, IParentContextService parentContextService)
    : IRequestHandler<GetKidByIdQuery, GetKidByIdResponse>
{
    public async Task<GetKidByIdResponse> Handle(GetKidByIdQuery request, CancellationToken cancellationToken)
    {
        var kid = await context.Kids.FindAsync([request.KidId], cancellationToken);

        if (kid is null)
        {
            throw new NotFoundException($"No kid exists with ID [{request.KidId}]");
        }

        var parentId = parentContextService.GetParentId();
        AuthorisationHelper.EnsureOwnershipOfResource(kid.ParentId, parentId);

        GetKidByIdMapper mapper = new();
        return mapper.KidToGetKidByIdResponse(kid);
    }
}
