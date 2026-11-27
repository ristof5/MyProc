using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.ViewModels.Users;

public class EditUserViewModel
{
    [Required]
    public string RUserId { get; set; } = string.Empty;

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

    [Required(ErrorMessage = "Role wajib dipilih.")]
    [Display(Name = "Role")]
    public int RoleId { get; set; }

    public UserStatus CurrentStatus { get; set; }

    public IEnumerable<SelectListItem> AvailableRoles { get; set; } = [];
}
