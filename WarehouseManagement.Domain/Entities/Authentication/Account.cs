namespace WarehouseManagement.Domain.Entities.Authentication;

public class Account
{
    # region Properties
    public string AccountId { get; private set; }
    public string AccountRoleId { get; private set; }
    public string Email { get; private set; }
    public string Password { get; private set; }
    public string SessionPermission { get; private set; }
    public bool IsHost { get; private set; }
    #endregion

    #region Foreign Keys

    public AccountRole AccountRole { get; private set; } = null!;

    #endregion

    private Account() { }


    public static Account Create(string email, string passwordHash, string roleId, bool isHost = false) => new()
    {
        AccountId = Guid.NewGuid().ToString(),
        Email = email,
        Password = passwordHash, // Always HASH
        AccountRoleId = roleId,
        SessionPermission = string.Empty,
        IsHost = isHost
    };
}
