using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyProc.Web.ViewModels.Auth;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [MaxLength(255)]
    [Display(Name = "Email Perusahaan")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama depan wajib diisi.")]
    [MaxLength(100)]
    [Display(Name = "Nama Depan")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nama belakang wajib diisi.")]
    [MaxLength(100)]
    [Display(Name = "Nama Belakang")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Site / Lokasi (Opsional)")]
    public string? Site { get; set; }

    [Required(ErrorMessage = "Departemen wajib diisi.")]
    [MaxLength(100)]
    [Display(Name = "Departemen")]
    public string Department { get; set; } = string.Empty;

    [Required(ErrorMessage = "Jabatan wajib diisi.")]
    [MaxLength(100)]
    [Display(Name = "Jabatan / Posisi")]
    public string Position { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role yang diajukan wajib dipilih.")]
    [Display(Name = "Role yang Diajukan")]
    public int RoleId { get; set; }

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

    public IEnumerable<SelectListItem> AvailableRoles { get; set; } = [];
}
