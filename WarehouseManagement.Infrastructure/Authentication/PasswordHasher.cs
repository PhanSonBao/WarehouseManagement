using Microsoft.AspNetCore.Identity;
using WarehouseManagement.Application.Common.Interfaces;

namespace WarehouseManagement.Infrastructure.Authentication;

public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<object> _inner = new();
    private static readonly object User = new();

    public string Hash(string password) => _inner.HashPassword(User, password);

    public bool Verify(string password, string passwordHash)
        => _inner.VerifyHashedPassword(User, passwordHash, password) != PasswordVerificationResult.Failed;
}
