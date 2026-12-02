# MyProc

Aplikasi web **e-Procurement / Purchasing** mandiri (*standalone*) berbasis **ASP.NET Core MVC (.NET 10)** dan **PostgreSQL**, dibangun secara bertahap dengan arsitektur *Modular Monolith*.

---

## Tech Stack
- **Runtime & Framework:** .NET 10 (`net10.0`), ASP.NET Core MVC (Razor Views)
- **Database & ORM:** PostgreSQL + Entity Framework Core (`Npgsql.EntityFrameworkCore.PostgreSQL`, `EFCore.NamingConventions` `snake_case`)
- **UI:** Bootstrap 5 + custom Wise-inspired theme (`wwwroot/css/wise-theme.css`) + font `Inter`
- **Excel (Fase Lanjutan):** `ClosedXML`

---

## Arsitektur Aktor & Portal
MyProc memisahkan pengguna internal dan pihak eksternal secara tegas di level tabel database, autentikasi, dan tampilan:

1. **Portal Internal (`/Auth/Login` → `master_user` + `config_role`):**
   - `Master` — Super Administrator (User Management, approval akun, Master Vendor, konfigurasi)
   - `User` — Pengguna internal di luar divisi purchasing (unit kerja / pembuat PR)
   - `Purchasing` — Tim procurement / buyer
2. **Vendor Portal (`/VendorPortal/Auth/Login` → `master_vendor`):**
   - `Vendor` — Rekanan eksternal melalui area terpisah (`Areas/VendorPortal`) dengan isolasi data berbasis `VendorId`.

---

## Struktur Proyek
```text
MyProc/
├── docs/
│   ├── DESIGN_ARCHITECTURE.md   # Acuan arsitektur, konvensi DB, & skema tabel
│   └── DESIGN_UI.md             # Acuan UI/UX design tokens & layout
├── src/MyProc.Web/
│   ├── Areas/VendorPortal/      # Portal khusus Vendor (Controllers, ViewModels, Views)
│   ├── Controllers/             # Controller tipis area internal
│   ├── Data/                    # AppDbContext, Configurations, Migrations, Seed
│   ├── Domain/                  # Entities & Enums murni
│   ├── Services/                # Business logic & Interfaces
│   ├── ViewModels/              # Model khusus Form & View
│   ├── Views/                   # Razor Views area internal
│   └── wwwroot/                 # Aset statis (Bootstrap, wise-theme.css, JS)
└── Myproc.slnx
```

---

## Cara Menjalankan di Lokal

### Prasyarat
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- PostgreSQL 15+ (misal melalui Laragon) dengan database `myproc`

### Langkah Setup
1. Salin `src/MyProc.Web/appsettings.Development.example.json` menjadi `src/MyProc.Web/appsettings.Development.json` dan sesuaikan `ConnectionStrings:DefaultConnection`.
2. Jalankan migrasi database:
   ```powershell
   cd src/MyProc.Web
   dotnet ef database update
   ```
3. Jalankan aplikasi:
   ```powershell
   dotnet run
   ```
4. Buka browser ke URL yang tampil di terminal (misal `http://localhost:5224`).

### Akun Seed Awal (Super Administrator)
Saat pertama kali berjalan, `DbSeeder` otomatis mengisi `config_role` (`Master`, `User`, `Purchasing`) dan 1 akun `Master` awal:
- **Email:** `superadmin@gmail.com`
- **Password:** `Admin@123!`

> Segera ubah password default melalui menu **Ubah Password** jika digunakan di lingkungan non-lokal.

---

## Status Pengembangan
- [x] **Tahap 1A:** Fondasi proyek, PostgreSQL + EF Core, `config_role` & `master_user`, Auth Internal (`Login`, `Register PENDING`, `ChangePassword`), dan User Management (`Master`)
- [x] **Tahap 1B:** `master_vendor` (inti autentikasi), Master Vendor internal (`Master` & `Purchasing`), dan `Areas/VendorPortal` terpisah
- [ ] **Fase 2:** Perluasan Master Data (`master_vendor` lengkap, Department/Site, Item & UoM)
- [ ] **Fase 3:** Purchase Request (PR) & PR Outstanding (+ upload Excel `ClosedXML`)
- [ ] **Fase 4:** Purchase Order (PO) & integrasi tampilan PO di `VendorPortal`
- [ ] **Fase 5:** BAST Online, Invoice, 3-Way Matching, & `MockErpIntegrationService`

---

## Referensi Desain
- [Architecture & Database Design](docs/DESIGN_ARCHITECTURE.md)
- [UI Design System](docs/DESIGN_UI.md)
