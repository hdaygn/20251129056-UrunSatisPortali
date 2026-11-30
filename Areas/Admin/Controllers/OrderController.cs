using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Areas.Admin.Controllers;

public class OrderController : AdminController
{
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Product> _products;

    public OrderController(IRepository<Order> orders, IRepository<Product> products)
    {
        _orders = orders;
        _products = products;
    }

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        ViewBag.Status = status;
        var query = _orders.Query(x => x.User!, x => x.Items);
        if (status.HasValue)
            query = query.Where(x => x.Status == status);

        return View(await query.OrderByDescending(x => x.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Detail(int id)
    {
        var order = await _orders.Query(x => x.User!)
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null) return NotFound();
        return View(order);
    }

    /// <summary>AJAX: sipariş durumunu günceller. İptal edilirse stok geri eklenir.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
    {
        var order = await _orders.Query()
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (order == null)
            return Json(new { success = false, message = "Sipariş bulunamadı." });

        if (order.Status == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
            return Json(new { success = false, message = "İptal edilmiş sipariş tekrar açılamaz." });

        // İptal edilince ürünler stoğa geri döner
        if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
        {
            foreach (var item in order.Items.Where(i => i.Product != null))
                item.Product!.Stock += item.Quantity;
        }

        order.Status = status;
        await _orders.SaveAsync();

        return Json(new
        {
            success = true,
            message = $"{order.OrderNumber} → {status.DisplayName()}",
            badge = status.BadgeClass(),
            text = status.DisplayName()
        });
    }
}
