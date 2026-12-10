using MediatR;

namespace ChorePoint.Application.RequestHandlers.Kid.GetKidSelf;

public record GetKidSelfQuery : IRequest<GetKidSelfResponse>;
