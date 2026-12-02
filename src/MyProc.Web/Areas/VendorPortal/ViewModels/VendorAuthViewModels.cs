using System.ComponentModel.DataAnnotations;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.Areas.VendorPortal.ViewModels;

public class VendorLoginViewModel
{
    [Required(ErrorMessage = "Kode Vendor atau Email wajib diisi.")]
    [Display(Name = "Kode Vendor atau Email")]
    public string LoginIdentifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ingat sesi saya")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class VendorRegisterViewModel
{
    [Required(ErrorMessage = "Nama perusahaan vendor wajib diisi.")]
    [MaxLength(255)]
    [Display(Name = "Nama Perusahaan Vendor")]
    public string VendorName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [MaxLength(255)]
    [Display(Name = "Email PIC / Perusahaan")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [MinLength(8, ErrorMessage = "Password minimal 8 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password wajib diisi.")]
    [Compare(nameof(Password), ErrorMessage = "Konfirmasi password tidak cocok.")]
    [DataType(DataType.Password)]
    [Display(Name = "Konfirmasi Password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class VendorChangePasswordViewModel
{
    [Required(ErrorMessage = "Password saat ini wajib diisi.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Saat Ini")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password baru wajib diisi.")]
    [MinLength(8, ErrorMessage = "Password baru minimal 8 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Baru")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password baru wajib diisi.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi password baru tidak cocok.")]
    [DataType(DataType.Password)]
    [Display(Name = "Konfirmasi Password Baru")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class VendorDashboardViewModel
{
    public int VendorId { get; set; }
    public string VendorLoginCode { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public VendorStatus ActiveStatus { get; set; }
    public DateTimeOffset? LastLoginAt { get; set; }
}
