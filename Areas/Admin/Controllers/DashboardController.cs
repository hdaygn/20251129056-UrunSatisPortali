using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Areas.Admin.Controllers;

public class DashboardController : AdminController
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<AppUser> _users;

    public DashboardController(IRepository<Product> products, IRepository<Order> orders, IRepository<AppUser> users)
    {
        _products = products;
        _orders = orders;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var validOrders = _orders.Query().Where(x => x.Status != OrderStatus.Cancelled);

        // Son 7 günün satış grafiği
        var start = DateTime.Today.AddDays(-6);
        var daily = await validOrders
            .Where(x => x.CreatedAt >= start)
            .GroupBy(x => x.CreatedAt.Date)
            .Select(g => new { Day = g.Key, Total = g.Sum(x => x.TotalAmount) })
            .ToListAsync();

        var model = new DashboardViewModel
        {
            ProductCount = await _products.CountAsync(),
            LowStockCount = await _products.CountAsync(x => x.Stock <= 5),
            OrderCount = await _orders.CountAsync(),
            PendingOrderCount = await _orders.CountAsync(x => x.Status == OrderStatus.Pending),
            CustomerCount = await _users.CountAsync(x => x.Role == UserRoles.Customer),
            Revenue = await validOrders.SumAsync(x => (decimal?)x.TotalAmount) ?? 0,
            LatestOrders = await _orders.Query(x => x.User!).OrderByDescending(x => x.CreatedAt).Take(5).ToListAsync(),
            LowStockProducts = await _products.Query().Where(x => x.Stock <= 5).OrderBy(x => x.Stock).Take(5).ToListAsync()
        };

        for (var d = start; d <= DateTime.Today; d = d.AddDays(1))
        {
            model.ChartLabels.Add(d.ToString("dd.MM"));
            model.ChartValues.Add(daily.FirstOrDefault(x => x.Day == d)?.Total ?? 0);
        }

        return View(model);
    }
}
