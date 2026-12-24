using WarehouseManagement.Domain.Entities.Authentication;

namespace WarehouseManagement.Domain.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByEmailAsync(string email, CancellationToken ct = default);
}
