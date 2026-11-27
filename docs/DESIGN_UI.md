# MyProc — UI Design System (Wise-Inspired)

Dokumen ini mengatur konsistensi tampilan UI/UX **MyProc**, mengadaptasi prinsip desain **Wise** ke dalam aplikasi web dashboard e-Procurement yang ringan, bersih, dan bebas masalah hak cipta.

---

## 1. Filosofi Visual
- **Bersih & Tenang:** Mengutamakan kontras permukaan (*surface contrast*) antara latar belakang halaman sage lembut dan kartu putih bersih—tanpa bayangan berlebihan atau dekorasi berat.
- **Satu Aksen Utama:** Warna hijau limau **Wise Green (`#9fe870`)** dipakai khusus untuk tombol aksi utama (*Primary CTA*) dan aksen brand, bukan untuk indikator status sukses.
- **Ramah & Konsisten:** Sudut membulat yang konsisten (`24px` untuk card/modal/tombol pill utama, `12px` untuk input form & tabel).
- **Ringan di Stack MVC:** Dibangun di atas **Bootstrap 5** (bawaan ASP.NET Core MVC) + CSS Variables & komponen kustom di `wwwroot/css/wise-theme.css`, tanpa pipeline Node.js/Tailwind tambahan.

---

## 2. Color Tokens

### Brand & Primary CTA
| Token CSS | Hex | Kegunaan |
|---|---|---|
| `--wise-primary` | `#9fe870` | Tombol CTA utama, active highlight |
| `--wise-primary-hover` | `#cdffad` | State hover tombol CTA utama |
| `--wise-primary-active` | `#c5edab` | State active/pressed tombol utama |
| `--wise-primary-pale` | `#e2f6d5` | Tint lembut untuk highlight/badge positif |

### Surfaces
| Token CSS | Hex | Kegunaan |
|---|---|---|
| `--wise-canvas-soft` | `#e8ebe6` | Latar belakang utama halaman (*sage canvas*) |
| `--wise-canvas` | `#ffffff` | Latar kartu (*card*), form container, tabel, topbar |
| `--wise-border-subtle` | `#d3d7cf` | Garis pemisah tabel & border halus |

### Text / Ink
| Token CSS | Hex | Kegunaan |
|---|---|---|
| `--wise-ink` | `#0e0f0c` | Judul, teks utama, teks di atas tombol CTA, border fokus input |
| `--wise-ink-deep` | `#163300` | Teks kontras tinggi di atas permukaan hijau lembut |
| `--wise-body` | `#454745` | Teks isi / deskripsi sekunder |
| `--wise-mute` | `#868685` | Caption, placeholder, label kecil |

### Semantic Status (Untuk Status User, PR, PO, BAST, Invoice)
| Status | Background | Text Color | Border / Dot |
|---|---|---|---|
| `ACTIVE` / `APPROVED` | `#e2f6d5` | `#054d28` | `#2ead4b` |
| `PENDING` / `SUBMITTED` | `#fff3bf` | `#4a3b1c` | `#ffd11a` |
| `INACTIVE` | `#eef0ec` | `#454745` | `#868685` |
| `REJECT` / `CANCELLED` | `#fde8e8` | `#a72027` | `#d03238` |

---

## 3. Tipografi (Full `Inter` — Lisensi SIL OFL 1.1)
Menggunakan satu keluarga font **`Inter`** (aman copyright, ringan, tajam untuk teks dan angka):
- **Display / Hero / Login Title:** `Inter` weight `800`–`900`, `letter-spacing: -0.02em`
- **Page Title:** `24px–28px`, `Inter` weight `800`
- **Card / Section Heading:** `18px–20px`, `Inter` weight `600`
- **Body / Form Input:** `14px–15px`, `Inter` weight `400`
- **Label / Nav Link / Table Header / Button:** `13px–14px`, `Inter` weight `600`
- **Angka Tabel & Keuangan:** Wajib `font-variant-numeric: tabular-nums` agar nominal & qty sejajar rapi.

---

## 4. Bentuk (Shapes) & Elevasi
- **Main Card / Login Card / Modal:** `border-radius: 24px`, padding `24px`, background `#ffffff`, tanpa shadow berat (atau border halus `1px solid #d9ddd5`).
- **Primary & Secondary Button:** `border-radius: 24px` (pill), padding `10px 20px` di dashboard (`12px 24px` di form auth), font-weight `600`.
- **Form Input & Select:** `border-radius: 12px`, border `1px solid #c5c9c1` (fokus: `1.5px solid #0e0f0c`), padding `10px 14px`.
- **Status Pill Badge:** `border-radius: 9999px`, padding `4px 12px`, font `12px` weight `600`.

---

## 5. Pemisahan Identitas Visual Portal
Untuk mencegah kebingungan antara pengguna internal perusahaan dan pihak eksternal vendor:

1. **Portal Internal (`_LayoutInternal.cshtml`):**
   - Sidebar & halaman dominan **Light Theme**: latar `#e8ebe6`, sidebar `#ffffff`, kartu `#ffffff`, tombol aksi utama `#9fe870` (teks `#0e0f0c`).
   - Menu sidebar ditampilkan dinamis sesuai Role (`Master`, `User`, `Purchasing`).
2. **Vendor Portal (`Areas/VendorPortal/Views/Shared/_LayoutVendor.cshtml`):**
   - Mengadaptasi mode polaritas gelap Wise (*Dark Ink*): sidebar/header memakai **`#0e0f0c`** dengan aksen teks & badge **`#9fe870`**, sementara area kerja konten tetap terang (`#e8ebe6` + `#ffffff` cards) agar nyaman membaca tabel PO, BAST, dan Invoice.

---

## 6. Do's & Don'ts UI MyProc
- **DO:** Gunakan `#9fe870` hanya untuk tombol aksi utama (`Save`, `Login`, `Submit`, `Approve`, `Create`).
- **DO:** Pastikan teks di atas tombol `#9fe870` selalu gelap (`#0e0f0c` atau `#163300`), jangan pernah putih.
- **DO:** Gunakan palet semantik (`#e2f6d5`, `#fff3bf`, `#fde8e8`) untuk status data.
- **DON'T:** Jangan campur warna aksen sekunder mencolok lain (seperti biru default Bootstrap `#0d6efd`) pada tombol utama—timpa variable `--bs-primary` / gunakan class `.btn-wise-primary`.
- **DON'T:** Jangan gunakan sudut kotak tajam (`0px`–`4px`) pada tombol dan kartu utama.
