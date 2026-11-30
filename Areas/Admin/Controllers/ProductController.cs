using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Areas.Admin.Controllers;

/// <summary>
/// Ürün yönetimi. Liste, arama/filtre, stok güncelleme, yayın durumu ve silme AJAX ile çalışır.
/// </summary>
public class ProductController : AdminController
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;
    private readonly IRepository<OrderItem> _orderItems;
    private readonly IWebHostEnvironment _env;

    public ProductController(IRepository<Product> products, IRepository<Category> categories,
        IRepository<OrderItem> orderItems, IWebHostEnvironment env)
    {
        _products = products;
        _categories = categories;
        _orderItems = orderItems;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _categories.Query().OrderBy(x => x.Name).ToListAsync();
        return View();
    }

    /// <summary>AJAX: filtreye göre ürün tablosunu partial view (HTML) olarak döner.</summary>
    [HttpGet]
    public async Task<IActionResult> List(string? search, int? categoryId, string? stock)
    {
        var query = _products.Query(x => x.Category!);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(x => x.Name.Contains(s) || (x.Brand != null && x.Brand.Contains(s)));
        }

        if (categoryId is > 0)
            query = query.Where(x => x.CategoryId == categoryId);

        if (stock == "low")
            query = query.Where(x => x.Stock <= 5);

        var list = await query.OrderByDescending(x => x.Id).ToListAsync();
        return PartialView("_ProductTable", list);
    }

    /// <summary>AJAX: stok miktarını günceller.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(int id, int stock)
    {
        if (stock < 0)
            return Json(new { success = false, message = "Stok negatif olamaz." });

        var p = await _products.GetByIdAsync(id);
        if (p == null)
            return Json(new { success = false, message = "Ürün bulunamadı." });

        p.Stock = stock;
        _products.Update(p);
        await _products.SaveAsync();
        return Json(new { success = true, message = $"{p.Name} stoğu {stock} olarak güncellendi.", stock });
    }

    /// <summary>AJAX: ürünü satışa açar / kapatır.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var p = await _products.GetByIdAsync(id);
        if (p == null)
            return Json(new { success = false, message = "Ürün bulunamadı." });

        p.IsActive = !p.IsActive;
        _products.Update(p);
        await _products.SaveAsync();
        return Json(new { success = true, isActive = p.IsActive, message = $"{p.Name} {(p.IsActive ? "satışa açıldı" : "satıştan kaldırıldı")}." });
    }

    /// <summary>AJAX: ürünü siler (siparişlerde geçmiyorsa).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _products.GetByIdAsync(id);
        if (p == null)
            return Json(new { success = false, message = "Ürün bulunamadı." });

        if (await _orderItems.AnyAsync(x => x.ProductId == id))
            return Json(new { success = false, message = "Siparişlerde geçen ürün silinemez, satıştan kaldırabilirsiniz." });

        DeleteImage(p.ImageUrl);
        _products.Remove(p);
        await _products.SaveAsync();
        return Json(new { success = true, message = $"{p.Name} silindi." });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ProductFormViewModel();
        await FillOptionsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel model)
    {
        ValidateImage(model);
        if (!ModelState.IsValid)
        {
            await FillOptionsAsync(model);
            return View("Form", model);
        }

        var p = new Product();
        MapToEntity(model, p);
        p.ImageUrl = await SaveImageAsync(model.Image);

        await _products.AddAsync(p);
        await _products.SaveAsync();

        Success($"{p.Name} eklendi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await _products.GetByIdAsync(id);
        if (p == null) return NotFound();

        var model = new ProductFormViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Brand = p.Brand,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            CategoryId = p.CategoryId,
            IsActive = p.IsActive,
            CurrentImageUrl = p.ImageUrl
        };
        await FillOptionsAsync(model);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel model)
    {
        var p = await _products.GetByIdAsync(model.Id);
        if (p == null) return NotFound();

        ValidateImage(model);
        if (!ModelState.IsValid)
        {
            model.CurrentImageUrl = p.ImageUrl;
            await FillOptionsAsync(model);
            return View("Form", model);
        }

        MapToEntity(model, p);
        if (model.Image != null)
        {
            DeleteImage(p.ImageUrl);
            p.ImageUrl = await SaveImageAsync(model.Image);
        }

        _products.Update(p);
        await _products.SaveAsync();

        Success($"{p.Name} güncellendi.");
        return RedirectToAction(nameof(Index));
    }

    // ---------- yardımcılar ----------

    private static void MapToEntity(ProductFormViewModel m, Product p)
    {
        p.Name = m.Name.Trim();
        p.Brand = m.Brand?.Trim();
        p.Description = m.Description;
        p.Price = m.Price;
        p.Stock = m.Stock;
        p.CategoryId = m.CategoryId;
        p.IsActive = m.IsActive;
    }

    private void ValidateImage(ProductFormViewModel model)
    {
        if (model.Image == null) return;
        var ext = Path.GetExtension(model.Image.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            ModelState.AddModelError(nameof(model.Image), "Sadece jpg, png veya webp yükleyebilirsiniz.");
        else if (model.Image.Length > 3 * 1024 * 1024)
            ModelState.AddModelError(nameof(model.Image), "Görsel en fazla 3 MB olabilir.");
    }

    private async Task<string?> SaveImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0) return null;

        var folder = Path.Combine(_env.WebRootPath, "images", "products");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/images/products/{fileName}";
    }

    private void DeleteImage(string? url)
    {
        if (string.IsNullOrEmpty(url)) return;
        var path = Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }

    private async Task FillOptionsAsync(ProductFormViewModel model)
    {
        model.CategoryOptions = (await _categories.Query().OrderBy(x => x.Name).ToListAsync())
            .Select(x => new SelectListItem(x.Name, x.Id.ToString()));
    }
}
