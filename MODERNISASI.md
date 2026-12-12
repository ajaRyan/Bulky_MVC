# Modernisasi Repository: Bulky_MVC

Tanggal: 2026-12-12  
Branch: `modernisasi`

## Ringkasan Versi (Sebelum vs Sesudah)

| Komponen / Paket | Sebelum | Sesudah |
| :--- | :--- | :--- |
| Target Framework (`Bulky.sln` & `BulkyWebRazor_Temp`) | `net8.0` (EOS Nov 2026) | `net10.0` (LTS, EOS Nov 2028) |
| `Microsoft.EntityFrameworkCore` & `.SqlServer` / `.Tools` / `.Sqlite` | `8.0.11` – `8.0.21` | `10.0.16` |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` & `.UI` | `8.0.11` – `8.0.21` | `10.0.16` |
| `Microsoft.AspNetCore.Authentication.Facebook` | `8.0.22` | `10.0.16` |
| `Microsoft.Extensions.Identity.Stores` (`BulkyBook.Models`) | `8.0.0-preview.2.23153.2` (preview) | Dihapus (tercakup oleh `FrameworkReference Microsoft.AspNetCore.App`) |
| `Microsoft.VisualStudio.Web.CodeGeneration.Design` (`BulkyWeb`) | `8.0.7` | Dihapus (hanya alat scaffolding design-time; sempat menarik kerentanan transitif NuGet) |
| Test Project | Tidak ada | `Bulky.Tests` (`xUnit 2.9.3`, `Microsoft.AspNetCore.Mvc.Testing 10.0.16`) |

## Perubahan dan Alasannya

1. **Perbaikan Baseline Build & Pembersihan Aset Kursus (`39c482f`)**
   - Memperbaiki syntax error `UserManagement.ManageUserRole` (`CS1001`) agar solusi dapat di-compile.
   - Menghapus folder `BulkyWeb/wwwroot/Course/` (~16,9 MB file materi kursus `.pptx`, `.txt`, dan gambar mentah) dari repositori.

2. **Keamanan & Isolasi Konfigurasi (`703a804`, `a09b809`)**
   - Menghapus `AppId` dan `AppSecret` Facebook yang sebelumnya hardcoded di `BulkyWeb/Program.cs` serta API key TinyMCE yang tertanam di `_Layout.cshtml`.
   - Kredensial Facebook (`Authentication:Facebook:*`) dan TinyMCE (`ExternalServices:TinyMceApiKey`) kini dibaca opsional dari `IConfiguration` / User Secrets / environment variables, sehingga aplikasi berjalan normal meski kredensial pihak ketiga tidak diisi.
   - Menambahkan `BulkyWeb/appsettings.Example.json` dan `.env.example`, serta mengonfigurasi `DefaultConnection` lokal menggunakan `(localdb)\MSSQLLocalDB`.

3. **Upgrade Bertahap `.NET 8 -> .NET 9 -> .NET 10 LTS` (`f4be9ac`, `f91a03d`, `a09b809`)**
   - Melakukan upgrade satu major version per langkah (`net8.0 -> net9.0 -> net10.0`) sambil memastikan seluruh proyek (`Bulky.sln` & `BulkyWebRazor_Temp`) tetap build.
   - Menghapus paket preview `Identity.Stores` dan paket scaffolding design-time `CodeGeneration.Design` sehingga audit kerentanan NuGet turun dari 5 kerentanan menjadi **0 vulnerabilities**.

4. **Perbaikan Bug Nyata (`a09b809`)**
   - `HomeController.Detail` POST: memperbaiki bug item keranjang yang tidak tersimpan saat menambah kuantitas produk yang sudah ada di keranjang (`_unitOfWork.Save()` sebelumnya tidak dipanggil).
   - `CartController.SummaryPost`: membersihkan `ShoppingCart` setelah order dibuat, mereset session cart ke `0`, dan mengganti `Save()` per-item dalam loop dengan satu kali `Save()`.
   - `OrderController.UpdateOrder`: menambahkan `[HttpPost]`, `[Authorize(Roles = ...)]`, null guard, dan parameter route `id` pada `RedirectToAction(nameof(Details), new { id })` (sebelumnya crash karena `id` hilang).
   - `Order/Details.cshtml`: mengaitkan `asp-action="CancelOrder"` pada tombol Cancel Order, memperbaiki kalkulasi subtotal item, dan mengaktifkan `Ship Order` untuk status `InProcess`.
   - `ProductController.Upsert`: membuat parameter `IFormFile? file` nullable (agar edit produk tanpa mengganti foto valid) dan memanggil `Directory.CreateDirectory(photoPath)`.
   - `DbInitializer`: mengganti blok `catch` kosong dengan logging `ILogger<DbInitializer>`.
   - `_Layout.cshtml`: memperbaiki spasi pada URL DataTables CSS, memperbaiki tag `</li>` Cart yang tidak tertutup, dan menghapus menu dummy.

5. **Fitur Tambahan & Suite Test (`bf030de`, `4cbbbd5`, `bb39210`)**
   - Menyelesaikan fitur `UserManagement` (ubah role & company user via `UserManager`, toggle dropdown company di UI, dan proteksi anti-self-lockout agar admin tidak mengunci dirinya sendiri).
   - Menambahkan pencarian buku (judul, penulis, ISBN) dan filter kategori di `Home/Index` (`HomeCatalogVM`).
   - Menambahkan tampilan Invoice Order siap cetak (`/Admin/Order/Invoice/{id}`) dengan pemeriksaan otorisasi pemilik order / staff.
   - Menambahkan `Bulky.Tests` (9 automated test menggunakan `WebApplicationFactory` + SQLite in-memory).

## Hal yang Perlu Dites Manual oleh Pemilik Repo

1. **Cabut/Rotate Secret Lama:**
   - Cabut atau reset **Facebook AppSecret** yang sempat hardcoded di `BulkyWeb/Program.cs` (commit lama `7d248f7`) melalui Meta Developer Console.
   - Periksa/rotate **TinyMCE API key** yang sebelumnya ada di `_Layout.cshtml` (atau batasi domain yang diizinkan di dashboard TinyMCE).
2. **Uji Alur UI di Browser Lokal:**
   - Jalankan aplikasi lalu login sebagai Admin default (lihat `DbInitializer.cs` untuk akun seed pengembangan lokal), uji upload foto produk, checkout cart sampai `OrderConfirmation`, ubah status order (`Start Processing` -> `Ship Order` -> `Printable Invoice`), dan `UserManagement` (`Permission` & `Lock/Unlock`).
3. **Konfigurasi Email / Pembayaran Nyata (Opsional):** `EmailSender` masih implementasi stub dan checkout memakai alur order internal tanpa Stripe gateway.
