using System.ComponentModel.DataAnnotations;

namespace MyProc.Web.ViewModels.Vendors;

public class ResetVendorPasswordViewModel
{
    [Required]
    public string RVendorId { get; set; } = string.Empty;

    public string VendorName { get; set; } = string.Empty;
    public string VendorEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password baru wajib diisi.")]
    [MinLength(8, ErrorMessage = "Password baru minimal 8 karakter.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password Baru")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Konfirmasi password baru wajib diisi.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Konfirmasi password tidak cocok.")]
    [DataType(DataType.Password)]
    [Display(Name = "Konfirmasi Password Baru")]
    public string ConfirmNewPassword { get; set; } = string.Empty;

    [Display(Name = "Wajibkan vendor mengganti password setelah login")]
    public bool RequirePasswordChange { get; set; } = true;
}
