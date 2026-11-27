using System.ComponentModel.DataAnnotations;

namespace MyProc.Web.ViewModels.Auth;

public class ChangePasswordViewModel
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
