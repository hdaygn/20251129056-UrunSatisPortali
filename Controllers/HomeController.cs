using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers;

public class HomeController : Controller
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Category> _categories;

    public HomeController(IRepository<Product> products, IRepository<Category> categories)
    {
        _products = products;
        _categories = categories;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search, string sort = "new")
    {
        var query = _products.Query(x => x.Category!)
            .Where(x => x.IsActive && x.Category!.IsActive);

        if (categoryId is > 0)
            query = query.Where(x => x.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(x => x.Name.Contains(s) || (x.Brand != null && x.Brand.Contains(s)));
        }

        query = sort switch
        {
            "price-asc" => query.OrderBy(x => x.Price),
            "price-desc" => query.OrderByDescending(x => x.Price),
            _ => query.OrderByDescending(x => x.Id)
        };

        var model = new StoreViewModel
        {
            Products = await query.ToListAsync(),
            Categories = await _categories.Query().Where(x => x.IsActive).OrderBy(x => x.Name).ToListAsync(),
            CategoryId = categoryId,
            Search = search,
            Sort = sort
        };
        return View(model);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var product = await _products.GetByIdAsync(id, x => x.Category!);
        if (product == null || !product.IsActive) return NotFound();

        ViewBag.Related = await _products.Query()
            .Where(x => x.CategoryId == product.CategoryId && x.Id != id && x.IsActive)
            .Take(4)
            .ToListAsync();

        return View(product);
    }

    public IActionResult Error() => View();
}
