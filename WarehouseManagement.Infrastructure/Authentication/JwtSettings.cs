namespace WarehouseManagement.Infrastructure.Authentication;

public class JwtSettings()
{
    public string Issuer { get; init; } = ""; // Who issued token
    public string Audience { get; init; } = ""; // Who are token for
    public string Secret { get; init; } = ""; // Get from user-secret
    public int AccessTokenMinutes { get; init; } = 15; // Time to live of token
}
