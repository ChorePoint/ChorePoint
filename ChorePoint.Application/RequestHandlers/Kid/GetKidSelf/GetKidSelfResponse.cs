namespace ChorePoint.Application.RequestHandlers.Kid.GetKidSelf;

public record GetKidSelfResponse(
    string Name,
    string Avatar,
    int? Age,
    int LifetimePoints,
    int SpendablePoints
);
