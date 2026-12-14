namespace WarehouseManagement.Domain.Entities.Authentication;

public class Account
{
    # region Properties
    public string AccountId { get; private set; }
    public string AccountRoleId { get; private set; }
    public string LoginEmail { get; private set; }
    public string LoginPassword { get; private set; }
    public bool IsHost { get; private set; }
    #endregion

    #region Foreign Keys

    public AccountRole AccountRole { get; private set; } = null!;

    #endregion
}