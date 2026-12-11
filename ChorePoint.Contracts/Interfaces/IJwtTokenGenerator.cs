namespace ChorePoint.Contracts.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateKidJwtToken(int parentId, int kidId, string email);
    string GenerateParentJwtToken(int parentId, string email);
}
