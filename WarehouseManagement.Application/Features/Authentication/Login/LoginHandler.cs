using WarehouseManagement.Domain.Interfaces;
using MediatR;
using WarehouseManagement.Application.Common.Interfaces;

namespace WarehouseManagement.Application.Features.Authentication.Login;

public class LoginHandler(IAccountRepository accounts, IPasswordHasher hasher,
    IJwtTokenGenerator jwt) : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var account = await accounts.GetByEmailAsync(email, ct);

        if (accounts is null || !hasher.Verify(command.Password, account?.Password ?? ""))
        {
            throw new UnauthorizedAccessException("Wrong Email or Password!");
        }

        var token = jwt.Generate(account);
        return new LoginResponse(token.Value, token.ExpiredAt);
    }
}
