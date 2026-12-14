namespace WarehouseManagement.Domain.Entities.Authentication;

public class AccountRole
{
    # region Properties
    public string AccountRoleId { get; private set; }
    public string RoleName { get; private set; }
    public string RolePermissions { get; private set; }
    public bool IsHost { get; private set; }
    # endregion
    
    # region Foreign Keys
    
    #endregion
}