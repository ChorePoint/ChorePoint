namespace ChorePoint.Contracts.Interfaces;

public interface IIdentityService
{
    bool IsParent();
    bool IsKid();
    int GetParentId();
    int GetKidId();
}
