using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Areas.Admin.Controllers;

public class CategoryController : AdminController
{
    private readonly IRepository<Category> _categories;

    public CategoryController(IRepository<Category> categories)
    {
        _categories = categories;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _categories.Query(x => x.Products).OrderBy(x => x.Name).ToListAsync();
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new CategoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        await _categories.AddAsync(new Category
        {
            Name = model.Name.Trim(),
            Description = model.Description,
            Icon = string.IsNullOrWhiteSpace(model.Icon) ? "bi-box" : model.Icon.Trim(),
            IsActive = model.IsActive
        });
        await _categories.SaveAsync();

        Success("Kategori eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var c = await _categories.GetByIdAsync(id);
        if (c == null) return NotFound();

        return View("Form", new CategoryFormViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Icon = c.Icon,
            IsActive = c.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        var c = await _categories.GetByIdAsync(model.Id);
        if (c == null) return NotFound();

        await ValidateAsync(model);
        if (!ModelState.IsValid) return View("Form", model);

        c.Name = model.Name.Trim();
        c.Description = model.Description;
        c.Icon = string.IsNullOrWhiteSpace(model.Icon) ? "bi-box" : model.Icon.Trim();
        c.IsActive = model.IsActive;
        _categories.Update(c);
        await _categories.SaveAsync();

        Success("Kategori güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await _categories.GetByIdAsync(id, x => x.Products);
        if (c == null) return NotFound();

        if (c.Products.Any())
        {
            Error("Bu kategoride ürün olduğu için silinemez. Yayından kaldırabilirsiniz.");
        }
        else
        {
            _categories.Remove(c);
            await _categories.SaveAsync();
            Success("Kategori silindi.");
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateAsync(CategoryFormViewModel model)
    {
        var name = model.Name?.Trim() ?? "";
        if (await _categories.AnyAsync(x => x.Name == name && x.Id != model.Id))
            ModelState.AddModelError(nameof(model.Name), "Bu isimde bir kategori zaten var.");
    }
}
