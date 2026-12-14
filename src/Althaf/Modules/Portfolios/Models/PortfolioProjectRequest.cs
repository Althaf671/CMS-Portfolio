using System.ComponentModel.DataAnnotations;
using Althaf.Web.Modules.Portfolios.Common.Enums;
using Althaf.Web.SharedKernel.Constants;

namespace Althaf.Web.Modules.Portfolios.Models;

public sealed record CreatePortfolioProjectRequest
{
    [Display(Name = "Judul Projek")]
    [Required(ErrorMessage = "Judul projek wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Judul projek harus antara 2 hingga 150 karakter.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(180, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 180 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 150 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Nama Klien")]
    [StringLength(100, ErrorMessage = "Nama klien maksimal 100 karakter.")]
    public string? ClientName { get; set; }

    [Display(Name = "Peran (Role)")]
    [Required(ErrorMessage = "Peran wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Peran harus antara 2 hingga 100 karakter.")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; set; } = [];

    [Display(Name = "Live / Repository URL")]
    [Url(ErrorMessage = "Format URL tidak valid.")]
    public string? LiveOrRepoUrl { get; set; }

    [Display(Name = "Video Demo URL")]
    [Url(ErrorMessage = "Format URL tidak valid.")]
    public string? VideoDemoUrl { get; set; }

    [Display(Name = "Tanggal Mulai")]
    public DateOnly? StartedAt { get; set; }

    [Display(Name = "Tanggal Selesai")]
    public DateOnly? CompletedAt { get; set; }

    [Display(Name = "Status Projek")]
    public ProjectStatus Status { get; set; } = ProjectStatus.Completed;

    [Display(Name = "Projek Unggulan")]
    public bool IsFeatured { get; set; }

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

    [Display(Name = "Case Study")]
    [StringLength(20000, ErrorMessage = "Case study maksimal 20000 karakter.")]
    public string? CaseStudy { get; set; }

    [Display(Name = "Key Features")]
    [StringLength(20000, ErrorMessage = "Key features maksimal 20000 karakter.")]
    public string? KeyFeatures { get; set; }

    [Display(Name = "Kategori")]
    [Required(ErrorMessage = "Kategori wajib dipilih.")]
    [StringLength(EntityConstant.UlidAbsoluteLength, MinimumLength = EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori tidak valid.")]
    public string PortfolioCategoryId { get; set; } = string.Empty;

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Foto Projek")]
    [Required(ErrorMessage = "Foto projek wajib diunggah.")]
    public IFormFile ImageFile { get; set; } = null!;
}

public sealed record EditPortfolioProjectRequest
{
    [Display(Name = "Judul Projek")]
    [Required(ErrorMessage = "Judul projek wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Judul projek harus antara 2 hingga 150 karakter.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(180, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 180 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 150 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Nama Klien")]
    [StringLength(100, ErrorMessage = "Nama klien maksimal 100 karakter.")]
    public string? ClientName { get; set; }

    [Display(Name = "Peran (Role)")]
    [Required(ErrorMessage = "Peran wajib diisi.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Peran harus antara 2 hingga 100 karakter.")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; set; } = [];

    [Display(Name = "Live / Repository URL")]
    [Url(ErrorMessage = "Format URL tidak valid.")]
    public string? LiveOrRepoUrl { get; set; }

    [Display(Name = "Video Demo URL")]
    [Url(ErrorMessage = "Format URL tidak valid.")]
    public string? VideoDemoUrl { get; set; }

    [Display(Name = "Tanggal Mulai")]
    public DateOnly? StartedAt { get; set; }

    [Display(Name = "Tanggal Selesai")]
    public DateOnly? CompletedAt { get; set; }

    [Display(Name = "Status Projek")]
    public ProjectStatus Status { get; set; } = ProjectStatus.Completed;

    [Display(Name = "Projek Unggulan")]
    public bool IsFeatured { get; set; }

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

    [Display(Name = "Case Study")]
    [StringLength(20000, ErrorMessage = "Case study maksimal 20000 karakter.")]
    public string? CaseStudy { get; set; }

    [Display(Name = "Key Features")]
    [StringLength(20000, ErrorMessage = "Key features maksimal 20000 karakter.")]
    public string? KeyFeatures { get; set; }

    [Display(Name = "Status Publikasi")]
    public bool? IsPublished { get; set; }

    [Display(Name = "Kategori")]
    [StringLength(EntityConstant.UlidAbsoluteLength, MinimumLength = EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori tidak valid.")]
    public string? PortfolioCategoryId { get; set; }

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Foto Projek")]
    public IFormFile? ImageFile { get; set; }
}
