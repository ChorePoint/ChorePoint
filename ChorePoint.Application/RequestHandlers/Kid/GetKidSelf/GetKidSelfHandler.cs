using ChorePoint.Contracts.Interfaces;
using ChorePoint.Domain.Exceptions;

using MediatR;

namespace ChorePoint.Application.RequestHandlers.Kid.GetKidSelf;

public class GetKidSelfHandler(IAppDbContext context, IIdentityService identityService) : IRequestHandler<GetKidSelfQuery, GetKidSelfResponse>
{
    public async Task<GetKidSelfResponse> Handle(GetKidSelfQuery request, CancellationToken cancellationToken)
    {
        var kidId = identityService.GetKidId();

        var kid = await context.Kids.FindAsync([kidId], cancellationToken);

        if (kid == null)
        {
            throw new NotFoundException($"No kid exists with ID [{kidId}]");
        }

        GetKidSelfMapper mapper = new();
        return mapper.KidToGetKidSelfResponse(kid);
    }
}
