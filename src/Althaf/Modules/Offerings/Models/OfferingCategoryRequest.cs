using System.ComponentModel.DataAnnotations;
using Althaf.Web.Modules.Offerings.Common.Enums;

namespace Althaf.Web.Modules.Offerings.Models;

public sealed record CreateOfferingCategoryRequest
{
    [Display(Name = "Nama Kategori Jasa")]
    [Required(ErrorMessage = "Nama kategori jasa wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama kategori jasa harus antara 2 hingga 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 120 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 100 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    [Required(ErrorMessage = "Nama ikon wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Nama ikon harus antara 2 hingga 50 karakter.")]
    public string IconName { get; set; } = string.Empty;

    [Display(Name = "Kategori Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Harga Mulai")]
    [Range(0, double.MaxValue, ErrorMessage = "Harga mulai tidak boleh negatif.")]
    public decimal? StartingPrice { get; set; }

    [Display(Name = "Estimasi Pengerjaan")]
    [StringLength(100, ErrorMessage = "Estimasi pengerjaan maksimal 100 karakter.")]
    public string? DeliveryEstimate { get; set; }

    [Display(Name = "Label CTA")]
    [StringLength(60, ErrorMessage = "Label CTA maksimal 60 karakter.")]
    public string? CtaLabel { get; set; }

    [Display(Name = "URL CTA")]
    [StringLength(500, ErrorMessage = "URL CTA maksimal 500 karakter.")]
    public string? CtaUrl { get; set; }

    [Display(Name = "Teks Lencana")]
    [StringLength(50, ErrorMessage = "Teks lencana maksimal 50 karakter.")]
    public string? BadgeText { get; set; }

    [Display(Name = "Target Audiens")]
    [StringLength(100, ErrorMessage = "Target audiens maksimal 100 karakter.")]
    public string? TargetAudience { get; set; }

    [Display(Name = "Meta Title")]
    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Meta title harus antara 2 hingga 100 karakter.")]
    public string MetaTitle { get; set; } = string.Empty;

    [Display(Name = "Meta Description")]
    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Meta description harus antara 5 hingga 300 karakter.")]
    public string MetaDescription { get; set; } = string.Empty;

    [Display(Name = "Deskripsi")]
    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "Deskripsi harus antara 10 hingga 20000 karakter.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Tipe Jasa")]
    public ServiceType Type { get; set; }

    [Display(Name = "Membutuhkan Jadwal")]
    public bool RequiresSchedule { get; set; }

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Foto Jasa")]
    [Required(ErrorMessage = "Foto jasa wajib diunggah.")]
    public IFormFile ImageFile { get; set; } = null!;
}

public sealed record EditOfferingCategoryRequest
{
    [Display(Name = "Nama Kategori Jasa")]
    [Required(ErrorMessage = "Nama kategori jasa wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama kategori jasa harus antara 2 hingga 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 120 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 100 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    [Required(ErrorMessage = "Nama ikon wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Nama ikon harus antara 2 hingga 50 karakter.")]
    public string IconName { get; set; } = string.Empty;

    [Display(Name = "Kategori Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Harga Mulai")]
    [Range(0, double.MaxValue, ErrorMessage = "Harga mulai tidak boleh negatif.")]
    public decimal? StartingPrice { get; set; }

    [Display(Name = "Estimasi Pengerjaan")]
    [StringLength(100, ErrorMessage = "Estimasi pengerjaan maksimal 100 karakter.")]
    public string? DeliveryEstimate { get; set; }

    [Display(Name = "Label CTA")]
    [StringLength(60, ErrorMessage = "Label CTA maksimal 60 karakter.")]
    public string? CtaLabel { get; set; }

    [Display(Name = "URL CTA")]
    [StringLength(500, ErrorMessage = "URL CTA maksimal 500 karakter.")]
    public string? CtaUrl { get; set; }

    [Display(Name = "Teks Lencana")]
    [StringLength(50, ErrorMessage = "Teks lencana maksimal 50 karakter.")]
    public string? BadgeText { get; set; }

    [Display(Name = "Target Audiens")]
    [StringLength(100, ErrorMessage = "Target audiens maksimal 100 karakter.")]
    public string? TargetAudience { get; set; }

    [Display(Name = "Meta Title")]
    [Required(ErrorMessage = "Meta title wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Meta title harus antara 2 hingga 100 karakter.")]
    public string MetaTitle { get; set; } = string.Empty;

    [Display(Name = "Meta Description")]
    [Required(ErrorMessage = "Meta description wajib diisi.")]
    [StringLength(300, MinimumLength = 5, ErrorMessage = "Meta description harus antara 5 hingga 300 karakter.")]
    public string MetaDescription { get; set; } = string.Empty;

    [Display(Name = "Deskripsi")]
    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "Deskripsi harus antara 10 hingga 20000 karakter.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Tipe Jasa")]
    public ServiceType Type { get; set; }

    [Display(Name = "Membutuhkan Jadwal")]
    public bool RequiresSchedule { get; set; }

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Status Ketersediaan")]
    public bool? IsActive { get; set; }

    [Display(Name = "Foto Jasa")]
    public IFormFile? ImageFile { get; set; }
}
