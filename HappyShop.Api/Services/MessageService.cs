namespace HappyShop.Api.Services;

public class MessageService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly Dictionary<string, Dictionary<string, string>> _messages = new()
    {
        ["zh-TW"] = new()
        {
            ["Success"] = "成功",
            ["Username already exists"] = "使用者名稱已存在",
            ["Email already exists"] = "電子郵件已存在",
            ["Invalid username or password"] = "無效的使用者名稱或密碼",
            ["Account is disabled"] = "帳號已停用",
            ["User not found"] = "找不到使用者",
            ["Old password is incorrect"] = "舊密碼不正確",
            ["Password changed successfully"] = "密碼修改成功",
            ["Category not found"] = "找不到分類",
            ["Parent category not found"] = "找不到父分類",
            ["Cannot delete category with products"] = "無法刪除含有商品的分類",
            ["Deleted successfully"] = "刪除成功",
            ["Product not found"] = "找不到商品",
            ["Product not found or not available"] = "找不到商品或商品不可用",
            ["Cart item not found"] = "找不到購物車項目",
            ["Updated successfully"] = "更新成功",
            ["Removed successfully"] = "移除成功",
            ["Cart cleared"] = "購物車已清空",
            ["Order items cannot be empty"] = "訂單項目不能為空",
            ["Some products not found or not available"] = "部分商品不存在或不可用",
            ["Order not found"] = "找不到訂單",
        },
        ["zh-CN"] = new()
        {
            ["Success"] = "成功",
            ["Username already exists"] = "用户名已存在",
            ["Email already exists"] = "邮箱已存在",
            ["Invalid username or password"] = "无效的用户名或密码",
            ["Account is disabled"] = "账号已停用",
            ["User not found"] = "找不到用户",
            ["Old password is incorrect"] = "旧密码不正确",
            ["Password changed successfully"] = "密码修改成功",
            ["Category not found"] = "找不到分类",
            ["Parent category not found"] = "找不到父分类",
            ["Cannot delete category with products"] = "无法删除含有商品的分类",
            ["Deleted successfully"] = "删除成功",
            ["Product not found"] = "找不到商品",
            ["Product not found or not available"] = "找不到商品或商品不可用",
            ["Cart item not found"] = "找不到购物车项目",
            ["Updated successfully"] = "更新成功",
            ["Removed successfully"] = "移除成功",
            ["Cart cleared"] = "购物车已清空",
            ["Order items cannot be empty"] = "订单项目不能为空",
            ["Some products not found or not available"] = "部分商品不存在或不可用",
            ["Order not found"] = "找不到订单",
        },
        ["th"] = new()
        {
            ["Success"] = "สำเร็จ",
            ["Username already exists"] = "ชื่อผู้ใช้นี้มีอยู่แล้ว",
            ["Email already exists"] = "อีเมลนี้มีอยู่แล้ว",
            ["Invalid username or password"] = "ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง",
            ["Account is disabled"] = "บัญชีถูกปิดใช้งาน",
            ["User not found"] = "ไม่พบผู้ใช้",
            ["Old password is incorrect"] = "รหัสผ่านเดิมไม่ถูกต้อง",
            ["Password changed successfully"] = "เปลี่ยนรหัสผ่านสำเร็จ",
            ["Category not found"] = "ไม่พบหมวดหมู่",
            ["Parent category not found"] = "ไม่พบหมวดหมู่หลัก",
            ["Cannot delete category with products"] = "ไม่สามารถลบหมวดหมู่ที่มีสินค้า",
            ["Deleted successfully"] = "ลบสำเร็จ",
            ["Product not found"] = "ไม่พบสินค้า",
            ["Product not found or not available"] = "ไม่พบสินค้าหรือสินค้าไม่พร้อมจำหน่าย",
            ["Cart item not found"] = "ไม่พบรายการในตะกร้า",
            ["Updated successfully"] = "อัปเดตสำเร็จ",
            ["Removed successfully"] = "ลบสำเร็จ",
            ["Cart cleared"] = "ล้างตะกร้าแล้ว",
            ["Order items cannot be empty"] = "รายการสั่งซื้อต้องไม่ว่างเปล่า",
            ["Some products not found or not available"] = "บางสินค้าไม่พบหรือไม่พร้อมจำหน่าย",
            ["Order not found"] = "ไม่พบคำสั่งซื้อ",
        }
    };

    public MessageService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string T(string key)
    {
        var lang = GetLanguage();
        if (lang != "en" && _messages.TryGetValue(lang, out var langMessages) && langMessages.TryGetValue(key, out var translated))
            return translated;
        return key;
    }

    public string T(string template, params object[] args)
    {
        var translated = T(template);
        return string.Format(translated, args);
    }

    private string GetLanguage()
    {
        var acceptLang = _httpContextAccessor.HttpContext?.Request.Headers["Accept-Language"].ToString();
        if (string.IsNullOrEmpty(acceptLang)) return "en";

        var lang = acceptLang.Split(',')[0].Trim().Split(';')[0].Trim();
        if (lang.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase) ||
            lang.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase))
            return "zh-TW";
        if (lang.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";
        if (lang.StartsWith("th", StringComparison.OrdinalIgnoreCase))
            return "th";
        return "en";
    }
}
