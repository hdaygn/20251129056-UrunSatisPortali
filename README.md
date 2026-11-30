# ShopNova – Ürün Satış Portalı

İnternet Programcılığı I proje ödevi · Öğrenci No: **20251129056** (son rakam 6 → Ürün Satış Portalı)

## Teknolojiler
- ASP.NET Core MVC (.NET 10), Entity Framework Core 10 (**Code-First**), SQL Server LocalDB
- **Tek generic repository** (`Data/Repository.cs`)
- **Cookie bazlı** üye girişi ve rol ile yetkilendirme (Admin / Customer)
- Bootstrap 5, jQuery **AJAX**, Chart.js

## Veritabanı (tablo adları İngilizce)
`Categories`, `Products`, `Users`, `Orders`, `OrderItems`

## Ara sınav iş paketleri

| İş paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/Entities.cs` |
| Model / ViewModel | `Models/Entities.cs`, `ViewModels/ViewModels.cs` |
| Bağlantı ve migration | `appsettings.json`, `Data/ShopContext.cs`, `Program.cs`, `Migrations/` |
| Repository | `Data/Repository.cs` (tek, generic) |
| Admin panel tasarımı | `Areas/Admin/Views/Shared/_PanelLayout.cshtml`, `wwwroot/css/panel.css` |
| Cookie giriş ve yetki | `Program.cs` (AddCookie), `Controllers/AccountController.cs`, `Areas/Admin/Controllers/AdminController.cs` |
| Admin sayfaları | `Areas/Admin/Controllers`, `Areas/Admin/Views` |
| AJAX | `Areas/Admin/Views/Product/Index.cshtml` (`$.ajax`), `Areas/Admin/Views/Order/Index.cshtml`, `wwwroot/js/site.js` (sepete ekle) |

## Çalıştırma
1. `UrunSatisPortali.sln` dosyasını Visual Studio ile aç.
2. Paket Yöneticisi Konsolu'nda sırayla çalıştır:
   ```
   Add-Migration InitialCreate
   Update-Database
   ```
3. F5 ile çalıştır. Örnek veriler ilk açılışta otomatik eklenir.

| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | admin@shopnova.com | Admin123! |
| Üye | musteri@shopnova.com | Musteri123! |
