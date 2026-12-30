using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using WarehouseManagement.Application.Common.Interfaces;
using WarehouseManagement.Domain.Entities.Authentication;

namespace WarehouseManagement.Infrastructure.Authentication;

// CREATE Token here
public class JwtTokenGenerator(IOptions<JwtSettings> options) : IJwtTokenGenerator
{
    private readonly JwtSettings _settings = options.Value;

    public AccessToken Generate(Account account)
    {
        // Claim = information of user in payload
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.AccountId),
            new(JwtRegisteredClaimNames.Email, account.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("role", account.AccountRole.RoleName)
        };

        // Account with full permissions
        if (account.IsHost || account.AccountRole.IsHost)
        {
            claims.Add(new Claim("is_host", "true"));
        }

        // Split permission string, each permission become 1 claim "permission"
        claims.AddRange(account.AccountRole.RolePermissions
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(p => new Claim("permission", p)));

        // Get Access Token time from JwtSettings
        var expires = DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes); // Always use UTC
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));

        // Concatenate header + payload, then sign using HMAC-SHA256
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _settings.Issuer,
            Audience = _settings.Audience,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });

        return new AccessToken(token, expires);
    }
}
