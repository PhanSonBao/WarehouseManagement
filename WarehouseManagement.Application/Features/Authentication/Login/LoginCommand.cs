using MediatR;

namespace WarehouseManagement.Application.Features.Authentication.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
public record LoginResponse(string AccessToken, DateTime ExpiredAt);
