namespace ChorePoint.Infrastructure.Options;

public class AuthenticationOptions
{
    public const string ConfigurationSectionName = "Authentication";

    public string JwtKey { get; init; } = string.Empty;
    public string JwtIssuer { get; init; } = string.Empty;
    public string JwtAudience { get; init; } = string.Empty;
    public double JwtDuration { get; init; }
    public double JwtKidDuration { get; init; }
    public int KidLoginCodeLength { get; init; }
}
