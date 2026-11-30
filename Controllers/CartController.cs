using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Data;
using UrunSatisPortali.Helpers;
using UrunSatisPortali.Models;
using UrunSatisPortali.ViewModels;

namespace UrunSatisPortali.Controllers;

/// <summary>Sepet session'da tutulur. Ekleme AJAX ile yapılır.</summary>
public class CartController : Controller
{
    private const string CartKey = "Cart";

    private readonly IRepository<Product> _products;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<AppUser> _users;

    public CartController(IRepository<Product> products, IRepository<Order> orders, IRepository<AppUser> users)
    {
        _products = products;
        _orders = orders;
        _users = users;
    }

    private List<CartLine> GetCart() => HttpContext.Session.GetJson<List<CartLine>>(CartKey) ?? new();
    private void SaveCart(List<CartLine> cart) => HttpContext.Session.SetJson(CartKey, cart);

    public async Task<IActionResult> Index()
    {
        var model = await BuildCartAsync();
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _users.GetByIdAsync(User.UserId() ?? 0);
            model.ShippingAddress = user?.Address ?? string.Empty;
        }
        return View(model);
    }

    /// <summary>AJAX: ürünü sepete ekler, sepetteki toplam adedi döner.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1)
    {
        var product = await _products.GetByIdAsync(productId);
        if (product == null || !product.IsActive)
            return Json(new { success = false, message = "Ürün bulunamadı." });

        var cart = GetCart();
        var line = cart.FirstOrDefault(x => x.ProductId == productId);
        var newQty = (line?.Quantity ?? 0) + Math.Max(1, quantity);

        if (newQty > product.Stock)
            return Json(new { success = false, message = $"Stokta sadece {product.Stock} adet var." });

        if (line == null) cart.Add(new CartLine { ProductId = productId, Quantity = newQty });
        else line.Quantity = newQty;

        SaveCart(cart);
        return Json(new { success = true, message = $"{product.Name} sepete eklendi.", count = cart.Sum(x => x.Quantity) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(x => x.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
    {
        var cart = GetCart();
        var line = cart.FirstOrDefault(x => x.ProductId == productId);
        if (line != null)
        {
            var product = await _products.GetByIdAsync(productId);
            if (quantity <= 0) cart.Remove(line);
            else line.Quantity = Math.Min(quantity, product?.Stock ?? quantity);
            SaveCart(cart);
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Siparişi tamamlar. Sadece üye girişi yapmış kullanıcılar.</summary>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CartViewModel form)
    {
        var model = await BuildCartAsync();
        model.ShippingAddress = form.ShippingAddress;
        model.Note = form.Note;

        if (!model.Items.Any())
            ModelState.AddModelError(string.Empty, "Sepetiniz boş.");

        foreach (var item in model.Items.Where(i => i.Quantity > i.Product.Stock))
            ModelState.AddModelError(string.Empty, $"{item.Product.Name} için yeterli stok yok (kalan: {item.Product.Stock}).");

        if (!ModelState.IsValid) return View("Index", model);

        var order = new Order
        {
            OrderNumber = "SN-" + DateTime.Now.ToString("yyMMddHHmmss"),
            UserId = User.UserId()!.Value,
            ShippingAddress = model.ShippingAddress,
            Note = model.Note,
            Status = OrderStatus.Pending,
            TotalAmount = model.Total
        };

        foreach (var item in model.Items)
        {
            order.Items.Add(new OrderItem { ProductId = item.Product.Id, Quantity = item.Quantity, UnitPrice = item.Product.Price });
            item.Product.Stock -= item.Quantity; // stoktan düş
        }

        await _orders.AddAsync(order);
        await _orders.SaveAsync();

        SaveCart(new List<CartLine>());
        TempData["Success"] = $"Siparişiniz alındı. Sipariş no: {order.OrderNumber}";
        return RedirectToAction("MyOrders", "Account");
    }

    private async Task<CartViewModel> BuildCartAsync()
    {
        var cart = GetCart();
        var ids = cart.Select(x => x.ProductId).ToList();
        var products = await _products.Query().Where(x => ids.Contains(x.Id)).ToListAsync();

        return new CartViewModel
        {
            Items = cart
                .Where(l => products.Any(p => p.Id == l.ProductId))
                .Select(l => new CartItemViewModel { Product = products.First(p => p.Id == l.ProductId), Quantity = l.Quantity })
                .ToList()
        };
    }
}
