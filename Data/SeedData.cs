using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UrunSatisPortali.Models;

namespace UrunSatisPortali.Data;

/// <summary>Veritabanı boşsa örnek kayıtları ekler.</summary>
public static class SeedData
{
    public static async Task RunAsync(ShopContext db, IPasswordHasher<AppUser> hasher)
    {
        if (!await db.Users.AnyAsync())
        {
            var admin = new AppUser { FullName = "Mağaza Yöneticisi", Email = "admin@shopnova.com", Role = UserRoles.Admin, Phone = "0555 000 00 00" };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin123!");

            var musteri = new AppUser { FullName = "Ayşe Yılmaz", Email = "musteri@shopnova.com", Role = UserRoles.Customer, Phone = "0555 222 22 22", Address = "Atatürk Cad. No:5 Konyaaltı / Antalya" };
            musteri.PasswordHash = hasher.HashPassword(musteri, "Musteri123!");

            db.Users.AddRange(admin, musteri);
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.AddRange(
                new Category { Name = "Elektronik", Icon = "bi-laptop", Description = "Telefon, bilgisayar ve aksesuarlar" },
                new Category { Name = "Giyim", Icon = "bi-bag", Description = "Kadın, erkek ve çocuk giyim" },
                new Category { Name = "Ev & Yaşam", Icon = "bi-house-heart", Description = "Mutfak, dekorasyon ve ev gereçleri" },
                new Category { Name = "Kitap", Icon = "bi-book", Description = "Roman, kişisel gelişim ve ders kitapları" },
                new Category { Name = "Spor", Icon = "bi-bicycle", Description = "Spor giyim ve ekipmanları" });
            await db.SaveChangesAsync();
        }

        if (!await db.Products.AnyAsync())
        {
            var c = await db.Categories.ToDictionaryAsync(x => x.Name, x => x.Id);
            db.Products.AddRange(
                new Product { Name = "Kablosuz Bluetooth Kulaklık", Brand = "SoundMax", Price = 1299.90m, Stock = 45, CategoryId = c["Elektronik"], Description = "40 saat pil ömrü, aktif gürültü engelleme." },
                new Product { Name = "Akıllı Saat Pro", Brand = "Techly", Price = 3499m, Stock = 12, CategoryId = c["Elektronik"], Description = "Nabız, uyku ve adım takibi, suya dayanıklı." },
                new Product { Name = "Mekanik Klavye", Brand = "KeyForge", Price = 1850m, Stock = 3, CategoryId = c["Elektronik"] },
                new Product { Name = "Basic Pamuklu Tişört", Brand = "Moda", Price = 249.90m, Stock = 120, CategoryId = c["Giyim"] },
                new Product { Name = "Slim Fit Kot Pantolon", Brand = "DenimCo", Price = 799m, Stock = 60, CategoryId = c["Giyim"] },
                new Product { Name = "Seramik Kahve Fincanı Seti", Brand = "EvimGüzel", Price = 459m, Stock = 25, CategoryId = c["Ev & Yaşam"], Description = "6 kişilik, bulaşık makinesinde yıkanabilir." },
                new Product { Name = "Dekoratif Masa Lambası", Brand = "Lumi", Price = 649.50m, Stock = 0, CategoryId = c["Ev & Yaşam"] },
                new Product { Name = "Suç ve Ceza", Brand = "Klasik Yayınları", Price = 145m, Stock = 80, CategoryId = c["Kitap"] },
                new Product { Name = "Atomik Alışkanlıklar", Brand = "Pegasus", Price = 210m, Stock = 40, CategoryId = c["Kitap"] },
                new Product { Name = "Yoga Matı 6mm", Brand = "FitLife", Price = 389m, Stock = 30, CategoryId = c["Spor"] });
            await db.SaveChangesAsync();
        }

        if (!await db.Orders.AnyAsync())
        {
            var musteri = await db.Users.FirstAsync(x => x.Role == UserRoles.Customer);
            var urunler = await db.Products.OrderBy(x => x.Id).Take(4).ToListAsync();

            Order Yeni(string no, int gunOnce, OrderStatus durum, params (Product p, int adet)[] kalemler)
            {
                var o = new Order
                {
                    OrderNumber = no,
                    UserId = musteri.Id,
                    Status = durum,
                    ShippingAddress = musteri.Address ?? "-",
                    CreatedAt = DateTime.Now.AddDays(-gunOnce)
                };
                foreach (var (p, adet) in kalemler)
                    o.Items.Add(new OrderItem { ProductId = p.Id, Quantity = adet, UnitPrice = p.Price });
                o.TotalAmount = o.Items.Sum(i => i.Quantity * i.UnitPrice);
                return o;
            }

            db.Orders.AddRange(
                Yeni("SN-100001", 6, OrderStatus.Delivered, (urunler[0], 1), (urunler[3], 2)),
                Yeni("SN-100002", 2, OrderStatus.Shipped, (urunler[1], 1)),
                Yeni("SN-100003", 0, OrderStatus.Pending, (urunler[2], 1), (urunler[0], 1)));
            await db.SaveChangesAsync();
        }
    }
}
