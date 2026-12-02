using System.ComponentModel.DataAnnotations;

namespace MyProc.Web.ViewModels.Vendors;

public class CreateVendorViewModel
{
    [MaxLength(50)]
    [Display(Name = "Kode Login Vendor (Opsional — otomatis jika kosong)")]
    public string? VendorLoginCode { get; set; }

    [Required(ErrorMessage = "Nama perusahaan vendor wajib diisi.")]
    [MaxLength(255)]
    [Display(Name = "Nama Perusahaan Vendor")]
    public string VendorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email vendor wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [MaxLength(255)]
    [Display(Name = "Email Vendor")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password awal wajib diisi.")]
    [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Awal")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password wajib diisi.")]
    [Compare(nameof(Password), ErrorMessage = "Konfirmasi password tidak cocok.")]
    [DataType(DataType.Password)]
    [Display(Name = "Konfirmasi Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Display(Name = "Wajibkan vendor mengganti password saat login pertama")]
    public bool RequirePasswordChange { get; set; } = true;
}
