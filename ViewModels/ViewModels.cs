using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.ViewModels;

// ---------------- Üyelik ----------------

public class LoginViewModel
{
    [Required(ErrorMessage = "E-posta giriniz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre giriniz.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Beni hatırla")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Ad soyad giriniz.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta giriniz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Display(Name = "Adres")]
    public string? Address { get; set; }

    [Required(ErrorMessage = "Şifre giriniz.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifreyi tekrar giriniz.")]
    [Compare(nameof(Password), ErrorMessage = "Şifreler aynı değil.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre Tekrar")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

// ---------------- Mağaza ----------------

public class StoreViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? Search { get; set; }
    public string Sort { get; set; } = "new";
}

/// <summary>Session'da tutulan sepet satırı.</summary>
public class CartLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartItemViewModel
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal LineTotal => Product.Price * Quantity;
}

public class CartViewModel
{
    public List<CartItemViewModel> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.LineTotal);

    [Required(ErrorMessage = "Teslimat adresi giriniz.")]
    [MaxLength(400)]
    [Display(Name = "Teslimat Adresi")]
    public string ShippingAddress { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Sipariş Notu")]
    public string? Note { get; set; }
}

// ---------------- Yönetim ----------------

public class DashboardViewModel
{
    public int ProductCount { get; set; }
    public int LowStockCount { get; set; }
    public int OrderCount { get; set; }
    public int PendingOrderCount { get; set; }
    public int CustomerCount { get; set; }
    public decimal Revenue { get; set; }
    public List<Order> LatestOrders { get; set; } = new();
    public List<Product> LowStockProducts { get; set; } = new();
    public List<string> ChartLabels { get; set; } = new();
    public List<decimal> ChartValues { get; set; } = new();
}

public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı giriniz.")]
    [MaxLength(60)]
    [Display(Name = "Kategori Adı")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [MaxLength(40)]
    [Display(Name = "İkon (Bootstrap Icons)")]
    public string Icon { get; set; } = "bi-box";

    [Display(Name = "Yayında")]
    public bool IsActive { get; set; } = true;
}

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ürün adı giriniz.")]
    [MaxLength(120)]
    [Display(Name = "Ürün Adı")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(60)]
    [Display(Name = "Marka")]
    public string? Brand { get; set; }

    [MaxLength(2000)]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }

    [Range(0.01, 10000000, ErrorMessage = "Geçerli bir fiyat giriniz.")]
    [Display(Name = "Fiyat (₺)")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stok 0 veya daha büyük olmalı.")]
    [Display(Name = "Stok")]
    public int Stock { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int CategoryId { get; set; }

    [Display(Name = "Satışta")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ürün Görseli")]
    public IFormFile? Image { get; set; }

    public string? CurrentImageUrl { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> CategoryOptions { get; set; } = Enumerable.Empty<SelectListItem>();
}

public class UserFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad soyad giriniz.")]
    [MaxLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta giriniz.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Telefon")]
    public string? Phone { get; set; }

    [Display(Name = "Adres")]
    public string? Address { get; set; }

    [Required]
    [Display(Name = "Rol")]
    public string Role { get; set; } = UserRoles.Customer;

    [Display(Name = "Hesap aktif")]
    public bool IsActive { get; set; } = true;

    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Password { get; set; }
}
