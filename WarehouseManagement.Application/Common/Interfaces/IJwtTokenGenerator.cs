using WarehouseManagement.Domain.Entities.Authentication;

namespace WarehouseManagement.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        AccessToken Generate(Account account);
    }
}
