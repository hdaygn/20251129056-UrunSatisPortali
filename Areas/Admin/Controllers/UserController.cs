using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Areas.Admin.Controllers;

public class UserController : AdminController
{
    private readonly IRepository<AppUser> _users;
    private readonly IRepository<Order> _orders;
    private readonly IPasswordHasher<AppUser> _hasher;

    public UserController(IRepository<AppUser> users, IRepository<Order> orders, IPasswordHasher<AppUser> hasher)
    {
        _users = users;
        _orders = orders;
        _hasher = hasher;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _users.Query(x => x.Orders).OrderBy(x => x.FullName).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new UserFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Yeni kullanıcı için şifre zorunlu.");

        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        var user = new AppUser();
        MapToEntity(model, user);
        user.PasswordHash = _hasher.HashPassword(user, model.Password!);

        await _users.AddAsync(user);
        await _users.SaveAsync();

        Success("Kullanıcı eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var u = await _users.GetByIdAsync(id);
        if (u == null) return NotFound();

        return View("Form", new UserFormViewModel
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Phone = u.Phone,
            Address = u.Address,
            Role = u.Role,
            IsActive = u.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UserFormViewModel model)
    {
        var u = await _users.GetByIdAsync(model.Id);
        if (u == null) return NotFound();

        if (model.Id == User.UserId() && (model.Role != UserRoles.Admin || !model.IsActive))
            ModelState.AddModelError(string.Empty, "Kendi yönetici yetkinizi kaldıramaz veya hesabınızı pasifleştiremezsiniz.");

        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        MapToEntity(model, u);
        if (!string.IsNullOrWhiteSpace(model.Password))
            u.PasswordHash = _hasher.HashPassword(u, model.Password);

        _users.Update(u);
        await _users.SaveAsync();

        Success("Kullanıcı güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (id == User.UserId())
        {
            Error("Kendi hesabınızı silemezsiniz.");
            return RedirectToAction(nameof(Index));
        }

        var u = await _users.GetByIdAsync(id);
        if (u == null) return NotFound();

        if (await _orders.AnyAsync(x => x.UserId == id))
        {
            Error("Siparişi olan kullanıcı silinemez, pasifleştirebilirsiniz.");
        }
        else
        {
            _users.Remove(u);
            await _users.SaveAsync();
            Success("Kullanıcı silindi.");
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateAsync(UserFormViewModel model)
    {
        if (model.Role != UserRoles.Admin && model.Role != UserRoles.Customer)
            ModelState.AddModelError(nameof(model.Role), "Geçersiz rol.");

        var email = model.Email?.Trim().ToLower() ?? "";
        if (await _users.AnyAsync(x => x.Email == email && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta başka bir hesapta kayıtlı.");
    }

    private static void MapToEntity(UserFormViewModel m, AppUser u)
    {
        u.FullName = m.FullName.Trim();
        u.Email = m.Email.Trim().ToLower();
        u.Phone = m.Phone;
        u.Address = m.Address;
        u.Role = m.Role;
        u.IsActive = m.IsActive;
    }
}
