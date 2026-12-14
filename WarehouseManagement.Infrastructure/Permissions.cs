namespace WarehouseManagement.Infrastructure;

public static class Permissions
{
    private static string ROLE_VIEW = "role-view";
    private static string ROLE_ADD = "role-add";
    private static string ROLE_EDIT = "role-edit";
    private static string ROLE_DELETE = "role-edit";

    private static string ACCOUNT_VIEW = "account-view";
    private static string ACCOUNT_ADD = "account-add";
    private static string ACCOUNT_EDIT = "account-edit";
    private static string ACCOUNT_DELETE = "account-delete";
        
    private static string PRODUCT_VIEW = "product-view";
    private static string PRODUCT_ADD = "product-add";
    private static string PRODUCT_EDIT = "product-edit";
    private static string PRODUCT_DELETE = "product-delete";
    
    /// <summary>
    /// Get List all
    /// </summary>
    public static Dictionary<string, string> GetAllPermissions()
    {
        Dictionary<string, string> list = new Dictionary<string, string>();
        
        // ROLE GROUP
        list.Add("group-1", "VAI TRÒ TÀI KHOẢN");
        list.Add(ROLE_VIEW, "Có thể xem vai trò tài khoản");
        list.Add(ROLE_ADD, "Có thể thêm vai trò tài khoản");
        list.Add(ROLE_EDIT, "Có thể chỉnh sửa vai trò tài khoản");
        list.Add(ROLE_DELETE, "Có thể xóa vai trò tài khoản");
        
        // ACCOUNT GROUP
        list.Add("group-2", "TÀI KHOẢN");
        list.Add(ACCOUNT_VIEW, "Có thể xem tài khoản");
        list.Add(ACCOUNT_ADD, "Có thể thêm tài khoản");
        list.Add(ACCOUNT_EDIT, "Có thể chỉnh sửa tài khoản");
        list.Add(ACCOUNT_DELETE, "Có thể xóa vai khoản");
        
        // ROLE GROUP
        list.Add("group-3", "SẢN PHẨM");
        list.Add(PRODUCT_VIEW, "Có thể xem sản phẩm");
        list.Add(PRODUCT_ADD, "Có thể thêm sản phẩm");
        list.Add(PRODUCT_EDIT, "Có thể chỉnh sửa sản phẩm");
        list.Add(PRODUCT_DELETE, "Có thể xóa sản phẩm");

        return list;
    }
}