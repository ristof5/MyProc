using System.ComponentModel.DataAnnotations;

namespace MyProc.Web.ViewModels.Auth;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [Display(Name = "Email Perusahaan")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password wajib diisi.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ingat sesi saya")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
