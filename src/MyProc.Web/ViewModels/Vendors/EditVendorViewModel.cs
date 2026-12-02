using System.ComponentModel.DataAnnotations;
using MyProc.Web.Domain.Enums;

namespace MyProc.Web.ViewModels.Vendors;

public class EditVendorViewModel
{
    [Required]
    public string RVendorId { get; set; } = string.Empty;

    [MaxLength(50)]
    [Display(Name = "Kode Login Vendor")]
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

    public VendorStatus CurrentStatus { get; set; }
}
