using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Areas.Admin.Controllers;

/// <summary>
/// Yönetim paneli controller'larının ortak sınıfı.
/// Sadece "Admin" rolündeki kullanıcılar erişebilir.
/// </summary>
[Area("Admin")]
[Authorize(Roles = UserRoles.Admin)]
public abstract class AdminController : Controller
{
    protected void Success(string message) => TempData["Success"] = message;
    protected void Error(string message) => TempData["Error"] = message;
}
