# MyProc — Architecture & Database Design Specification

Dokumen ini menjadi acuan tunggal (*single source of truth*) arsitektur backend, struktur folder, konvensi database PostgreSQL, dan alur autentikasi untuk aplikasi **MyProc** (Personal e-Procurement Web Application).

---

## 1. Tujuan & Stack Teknologi
- **Tujuan:** Membangun aplikasi web e-Procurement standalone (tanpa ketergantungan Oracle ERP), terinspirasi dari esensi alur kerja proyek referensi `e-Proc-staging`.
- **Runtime & Framework:** `.NET 10` (`net10.0`) — ASP.NET Core MVC (Razor Views).
- **Arsitektur:** Modular Monolith (1 Solution `Myproc.slnx`, 1 Web Project `MyProc.Web`).
- **Database:** PostgreSQL 15+ (lokal via Laragon, database `myproc`).
- **ORM:** Entity Framework Core 10 + `Npgsql.EntityFrameworkCore.PostgreSQL` + `EFCore.NamingConventions`.
- **Library Pendukung (Fase Lanjutan):** `ClosedXML` (parsing & export Excel).

---

## 2. Struktur Folder Project (`src/MyProc.Web`)
```text
src/MyProc.Web/
├── Areas/
│   └── VendorPortal/           # Portal khusus aktor eksternal (Vendor)
│       ├── Controllers/
│       ├── ViewModels/
│       └── Views/Shared/_LayoutVendor.cshtml
├── Controllers/                # Controller tipis untuk area internal
├── Data/
│   ├── Configurations/         # Fluent API (IEntityTypeConfiguration<T>)
│   ├── Migrations/             # EF Core Migrations
│   ├── Seed/                   # Database Seeder (config_role & akun Master awal)
│   └── AppDbContext.cs
├── Domain/
│   ├── Entities/               # Model bisnis murni (tanpa ketergantungan Web/HTTP)
│   └── Enums/                  # Enum domain (UserStatus, dll.)
├── Services/
│   ├── Auth/                   # Login, Register, Password, CurrentUserService
│   ├── Interfaces/             # Kontrak service
│   ├── MasterData/             # User management, Role, Vendor management
│   ├── Purchasing/             # (Fase 3-4) PR, PR Outstanding, PO
│   ├── Receiving/              # (Fase 5) BAST & 3-Way Matching
│   └── Integration/            # (Fase 5) Mock ERP Integration
├── ViewModels/                 # Model khusus Form & View (dilarang lempar Entity ke View)
├── Views/
│   └── Shared/_LayoutInternal.cshtml
└── wwwroot/                    # CSS (wise-theme.css), JS, Bootstrap, fonts/assets
```

---

## 3. Konvensi Database PostgreSQL
1. **Schema:** Seluruh tabel inti ditempatkan pada schema **`public`** (selaras dengan struktur `e-Proc-staging` agar familiar saat inspeksi via HeidiSQL).
2. **Penamaan:** Menggunakan `UseSnakeCaseNamingConvention()` sehingga seluruh nama tabel dan kolom di PostgreSQL otomatis memakai format **`snake_case`** tanpa perlu tanda kutip ganda (contoh: `master_user`, `user_id`, `role_id`).
3. **Tipe Waktu:** Seluruh kolom tanggal/waktu menggunakan `timestamptz` (`timestamp with time zone`) dalam **UTC** (`DateTimeOffset` / `DateTime.UtcNow`).
4. **Integritas Data (Soft-Disable):** Tidak ada *hard delete* pada data master (`config_role`, `master_user`, `master_vendor`). Penonaktifan dilakukan melalui perubahan `status` menjadi `INACTIVE`.

---

## 4. Pemisahan Aktor & Desain Tabel

Sistem memisahkan secara tegas **pengguna internal perusahaan** dan **pengguna eksternal (vendor)**, baik di level tabel database maupun di level portal/view:

### A. Pengguna Internal (`public.config_role` & `public.master_user`)

#### 1) Tabel `public.config_role`
Menyimpan daftar role internal (adaptasi dari `config_role` e-Proc):

| Kolom | Tipe | Keterangan |
|---|---|---|
| `role_id` | `serial` (PK) | Primary key |
| `role_name` | `varchar(50)` (Unique) | Nama role untuk ASP.NET Claim (`Master`, `User`, `Purchasing`) |
| `role_description` | `varchar(255)` | Deskripsi role (`Super Administrator`, `Internal User`, `Purchasing Team`) |
| `status_role` | `varchar(20)` | `ACTIVE` / `INACTIVE` (default `ACTIVE`) |
| `modify_date` | `timestamptz` | Waktu perubahan terakhir |
| `modify_by` | `varchar(255)` (nullable) | Email/identitas pengubah |

> **Catatan Tahap 1:** Belum menggunakan matriks akses dinamis per menu/halaman/tombol seperti e-Proc agar sistem tetap sederhana dan mudah dipahami. Otorisasi controller memakai `[Authorize(Roles = "Master,User,Purchasing")]` berbasis `config_role.role_name`.

#### 2) Tabel `public.master_user`
Menyimpan seluruh pengguna internal perusahaan (`Master`, `User`, `Purchasing`) — adaptasi dari DDL `master_user` e-Proc:

| Kolom | Tipe | Keterangan |
|---|---|---|
| `user_id` | `serial` (PK) | Primary key internal |
| `r_user_id` | `varchar(64)` (Unique) | ID publik acak (UUID/string) untuk parameter URL yang aman |
| `email` | `varchar(255)` (Unique) | Credential login internal (disimpan lowercase & trim) |
| `first_name` | `varchar(100)` | Nama depan |
| `last_name` | `varchar(100)` | Nama belakang |
| `site` | `varchar(100)` (nullable) | Lokasi / cabang kerja (opsional, tidak wajib jika perusahaan 1 lokasi) |
| `department` | `varchar(100)` | Departemen / divisi pengguna (wajib) |
| `position` | `varchar(100)` | Jabatan, mis. Staff, Buyer, Manager (wajib) |
| `role_id` | `integer` (FK → `config_role.role_id`) | Relasi ke `config_role` |
| `status` | `varchar(20)` | `PENDING` (default), `ACTIVE`, `INACTIVE`, `REJECT` |
| `password_hash` | `varchar(255)` | Hash password menggunakan `PasswordHasher<MasterUser>` |
| `flag_initial_change_password` | `boolean` | `true` jika wajib ganti password saat login pertama / reset |
| `date_last_change_password` | `timestamptz` (nullable) | Waktu terakhir ganti password |
| `last_login_at` | `timestamptz` (nullable) | Waktu login terakhir |
| `request_date` | `timestamptz` | Tanggal pengajuan/pembuatan akun |
| `approve_date` | `timestamptz` (nullable) | Tanggal persetujuan oleh `Master` |
| `modify_date` | `timestamptz` | Tanggal modifikasi terakhir |
| `modify_by` | `varchar(255)` (nullable) | Email pembuat/pengubah terakhir |

### B. Pengguna Eksternal (`public.master_vendor`) — Tahap 1B & Fase 2
- **`Vendor`** adalah perusahaan rekanan di luar perusahaan, disimpan terpisah di tabel `public.master_vendor` dan mengakses aplikasi melalui portal khusus `Areas/VendorPortal`.
- **Tahap 1B (Inti Autentikasi Vendor):**
  - Kolom awal: `vendor_id` (PK), `r_vendor_id` (Unique), `vendor_login_code` (Unique), `vendor_name`, `email` (Unique), `password_hash`, `flag_initial_change_password`, `active_status` (`PENDING`/`ACTIVE`/`INACTIVE`/`REJECT`), `last_login_at`, `request_date`, `approve_date`, `modify_date`, `modify_by`.
- **Fase 2 (Perluasan Master Vendor):**
  - Menambahkan kolom bisnis dari DDL `master_vendor` e-Proc (`country`, `legal_body`, `business_qualification`, `npwp`, `bank_name`, `bank_account_name`, `currency`, `bank_account_number`, `swift_code`, `term_of_payment`, `ppn`, `vendor_type`, dll.) melalui EF Core Migration bertahap.

---

## 5. Alur Autentikasi, Registrasi & Otorisasi

### A. Login & Cookie Authentication
- Menggunakan **Custom Cookie Authentication** (`CookieAuthenticationDefaults`) tanpa tabel ASP.NET Identity bawaan.
- **Portal Internal (`/Auth/Login`):**
  - Login menggunakan **`email` + `password`** terhadap `public.master_user`.
  - Syarat bisa login: `status == "ACTIVE"` dan `Role.StatusRole == "ACTIVE"`.
  - Jika `status == "PENDING"`, sistem menolak login dengan pesan informatif bahwa akun masih menunggu persetujuan Super Administrator.
  - Jika `flag_initial_change_password == true`, arahkan ke halaman Change Password.
- **Portal Vendor (`/VendorPortal/Auth/Login`):** *(dikerjakan pada Tahap 1B)*
  - Login menggunakan **`vendor_login_code` atau `email` + `password`** terhadap `public.master_vendor`.

### B. Claims & `ICurrentUserService`
Saat login berhasil, cookie menyimpan claims:
- `ClaimTypes.NameIdentifier`: `user_id` (atau `vendor_id`)
- `"r_user_id"` / `"public_id"`: `r_user_id` (atau `r_vendor_id`)
- `ClaimTypes.Email`: `email`
- `ClaimTypes.Name`: Nama lengkap user / nama vendor
- `ClaimTypes.Role`: `Master`, `User`, `Purchasing`, atau `Vendor`
- `"account_scope"`: `"Internal"` atau `"Vendor"`
- `"vendor_id"`: ID vendor (khusus login dari `master_vendor`)

Service `ICurrentUserService` membaca claims dari `IHttpContextAccessor` untuk dipakai di layer `Services` (audit trail `modify_by` dan isolasi data `VendorId`).

### C. Alur Status User (`PENDING` vs `ACTIVE`)
1. **Self-Registration (`/Auth/Register`):**
   - Pengguna baru mengisi form pengajuan akun (memilih role non-admin, misal `User` atau `Purchasing`).
   - Status otomatis tersimpan sebagai **`PENDING`**, `request_date = UtcNow`, `approve_date = null`.
   - `Master` meninjau di daftar **Pending Users**, lalu dapat **Approve** (`ACTIVE` + isi `approve_date`) atau **Reject** (`REJECT`).
2. **Pembuatan User oleh Super Administrator (`Master`):**
   - Ketika `Master` membuat user langsung dari menu **User Management → Create User**, status langsung diset **`ACTIVE`** dengan `approve_date = UtcNow` dan `modify_by = currentUser.Email`.

---

## 6. Aturan Kerja & Konvensi Coding
1. **Namespace:** Seluruh project web menggunakan root namespace `MyProc.Web`.
2. **Controller Tipis:** Controller hanya menerima request/ViewModel, mengecek `ModelState.IsValid`, memanggil Service, lalu mengembalikan `View` / `RedirectToAction`. Dilarang mengakses `AppDbContext` langsung dari Controller.
3. **Wajib `ViewModels`:** Jangan pernah mengikat Entity (`MasterUser`, `ConfigRole`, `MasterVendor`) langsung ke Razor View atau parameter action Controller.
4. **Async by Default:** Gunakan `async/await` + `CancellationToken` pada seluruh operasi query EF Core dan action Controller.
5. **Migrations Teratur:** Setiap perubahan schema Entity wajib disertai EF Core Migration yang terstruktur.

---

## 7. Roadmap Bertahap
- **Tahap 1A:** Fondasi + `config_role` + `master_user` + Seeder `Master` + Auth Internal (`/Auth/Login`, `/Auth/Register`, `/Auth/ChangePassword`) + CRUD & Approval User oleh `Master` + Dashboard Internal placeholder.
- **Tahap 1B:** `master_vendor` versi inti autentikasi + `Areas/VendorPortal` (`_LayoutVendor.cshtml`, Login Vendor, Dashboard Vendor placeholder, manajemen akun vendor dasar).
- **Fase 2:** Perluasan Master Data (`master_vendor` lengkap, Master Department/Site, Master Item & UoM).
- **Fase 3:** Purchase Request (PR) & PR Outstanding (termasuk simulasi upload Excel via `ClosedXML`).
- **Fase 4:** Purchase Order (PO) & tampilan PO di `VendorPortal`.
- **Fase 5:** BAST Online, Invoice, 3-Way Matching, & `IErpIntegrationService` (`MockErpIntegrationService`).
