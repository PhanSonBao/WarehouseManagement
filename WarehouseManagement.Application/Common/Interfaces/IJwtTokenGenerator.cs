using WarehouseManagement.Domain.Entities.Authentication;

public interface IJwtTokenGenerator
{
    AccessToken Generate(Account account);
}
