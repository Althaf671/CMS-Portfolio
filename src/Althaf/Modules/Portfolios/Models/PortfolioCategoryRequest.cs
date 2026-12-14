using System.ComponentModel.DataAnnotations;

namespace Althaf.Web.Modules.Portfolios.Models;

public sealed record CreatePortfolioCategoryRequest
{
    [Display(Name = "Nama Kategori")]
    [Required(ErrorMessage = "Nama kategori wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama kategori harus antara 2 hingga 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 120 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Urutan Tampil")]
    [Range(1, int.MaxValue, ErrorMessage = "Urutan tampil minimal 1.")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Kategori Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 100 karakter.")]
    public string TagLine { get; set; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    [Required(ErrorMessage = "Nama ikon wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Nama ikon harus antara 2 hingga 50 karakter.")]
    public string IconName { get; set; } = string.Empty;

    [Display(Name = "Teks Lencana")]
    [StringLength(50, ErrorMessage = "Teks lencana maksimal 50 karakter.")]
    public string? BadgeText { get; set; }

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

    [Display(Name = "Jasa Terkait")]
    public string? RelatedOfferingCategoryId { get; set; }

    [Display(Name = "Foto Kategori")]
    [Required(ErrorMessage = "Foto kategori wajib diunggah.")]
    public IFormFile ImageFile { get; set; } = null!;
}

public sealed record EditPortfolioCategoryRequest
{
    [Display(Name = "Nama Kategori")]
    [Required(ErrorMessage = "Nama kategori wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nama kategori harus antara 2 hingga 100 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 120 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Urutan Tampil")]
    [Range(1, int.MaxValue, ErrorMessage = "Urutan tampil minimal 1.")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Kategori Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 100 karakter.")]
    public string TagLine { get; set; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    [Required(ErrorMessage = "Nama ikon wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Nama ikon harus antara 2 hingga 50 karakter.")]
    public string IconName { get; set; } = string.Empty;

    [Display(Name = "Teks Lencana")]
    [StringLength(50, ErrorMessage = "Teks lencana maksimal 50 karakter.")]
    public string? BadgeText { get; set; }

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

    [Display(Name = "Status Ketersediaan")]
    [Required(ErrorMessage = "Status ketersediaan harus dipilih.")]
    public bool IsActive { get; set; }

    [Display(Name = "Jasa Terkait")]
    public string? RelatedOfferingCategoryId { get; set; }

    [Display(Name = "Foto Kategori")]
    public IFormFile? ImageFile { get; set; }
}
