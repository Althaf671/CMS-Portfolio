using System.ComponentModel.DataAnnotations;
using Althaf.Web.SharedKernel.Constants;

namespace Althaf.Web.Modules.Offerings.Models;

public sealed record CreateOfferingServiceRequest
{
    [Display(Name = "Kategori Jasa")]
    [Required(ErrorMessage = "Kategori jasa wajib dipilih.")]
    [StringLength(EntityConstant.UlidAbsoluteLength, MinimumLength = EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori jasa tidak valid.")]
    public string OfferingCategoryId { get; set; } = string.Empty;

    [Display(Name = "Nama Jasa")]
    [Required(ErrorMessage = "Nama jasa wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Nama jasa harus antara 2 hingga 150 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(180, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 180 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 150 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Deskripsi")]
    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "Deskripsi harus antara 10 hingga 20000 karakter.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Harga")]
    [Range(1000, 999_999_999_999.99, ErrorMessage = "Harga minimal Rp 1.000.")]
    public decimal Price { get; set; }

    [Display(Name = "Durasi (Menit)")]
    [Range(1, 10000, ErrorMessage = "Durasi harus antara 1 hingga 10.000 menit.")]
    public int? DurationInMinutes { get; set; }

    [Display(Name = "Maksimal Peserta")]
    [Range(1, 1000, ErrorMessage = "Maksimal peserta harus antara 1 hingga 1.000.")]
    public int? MaxParticipant { get; set; }

    [Display(Name = "Fasilitas")]
    public List<string> Inclusions { get; set; } = [];

    [Display(Name = "Estimasi Pengerjaan")]
    [StringLength(100, ErrorMessage = "Estimasi pengerjaan maksimal 100 karakter.")]
    public string? DeliveryEstimate { get; set; }

    [Display(Name = "Batas Revisi")]
    [Range(0, 100, ErrorMessage = "Batas revisi harus antara 0 hingga 100.")]
    public int? RevisionLimit { get; set; }

    [Display(Name = "Garansi / Support (Hari)")]
    [Range(0, 3650, ErrorMessage = "Durasi support harus antara 0 hingga 3.650 hari.")]
    public int? SupportDurationDays { get; set; }

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; set; } = [];

    [Display(Name = "Deliverables")]
    [StringLength(20000, ErrorMessage = "Deliverables maksimal 20000 karakter.")]
    public string? Deliverables { get; set; }

    [Display(Name = "Syarat & Ketentuan")]
    [StringLength(20000, ErrorMessage = "Syarat & ketentuan maksimal 20000 karakter.")]
    public string? TermsAndConditions { get; set; }

    [Display(Name = "Email Kontak")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(150, ErrorMessage = "Email maksimal 150 karakter.")]
    public string? ContactEmail { get; set; }

    [Display(Name = "Nomor HP / WhatsApp")]
    [StringLength(30, ErrorMessage = "Nomor HP maksimal 30 karakter.")]
    public string? ContactPhoneNumber { get; set; }

    [Display(Name = "Paket Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Paling Populer")]
    public bool IsPopular { get; set; }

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

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Foto Paket")]
    [Required(ErrorMessage = "Foto paket wajib diunggah.")]
    public IFormFile ImageFile { get; set; } = null!;
}

public sealed record EditOfferingServiceRequest
{
    [Display(Name = "Kategori Jasa")]
    [StringLength(EntityConstant.UlidAbsoluteLength, MinimumLength = EntityConstant.UlidAbsoluteLength, ErrorMessage = "ID kategori jasa tidak valid.")]
    public string? OfferingCategoryId { get; set; }

    [Display(Name = "Nama Jasa")]
    [Required(ErrorMessage = "Nama jasa wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Nama jasa harus antara 2 hingga 150 karakter.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Kode Singkatan")]
    [Required(ErrorMessage = "Kode singkatan wajib diisi.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Kode singkatan harus antara 2 hingga 50 karakter.")]
    public string ShortCode { get; set; } = string.Empty;

    [Display(Name = "Slug")]
    [Required(ErrorMessage = "Slug wajib diisi.")]
    [StringLength(180, MinimumLength = 2, ErrorMessage = "Slug harus antara 2 hingga 180 karakter.")]
    public string Slug { get; set; } = string.Empty;

    [Display(Name = "Tagline")]
    [Required(ErrorMessage = "Tagline wajib diisi.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Tagline harus antara 2 hingga 150 karakter.")]
    public string Tagline { get; set; } = string.Empty;

    [Display(Name = "Deskripsi")]
    [Required(ErrorMessage = "Deskripsi wajib diisi.")]
    [StringLength(20000, MinimumLength = 10, ErrorMessage = "Deskripsi harus antara 10 hingga 20000 karakter.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Harga")]
    [Range(1000, 999_999_999_999.99, ErrorMessage = "Harga minimal Rp 1.000.")]
    public decimal Price { get; set; }

    [Display(Name = "Durasi (Menit)")]
    [Range(1, 10000, ErrorMessage = "Durasi harus antara 1 hingga 10.000 menit.")]
    public int? DurationInMinutes { get; set; }

    [Display(Name = "Maksimal Peserta")]
    [Range(1, 1000, ErrorMessage = "Maksimal peserta harus antara 1 hingga 1.000.")]
    public int? MaxParticipant { get; set; }

    [Display(Name = "Fasilitas")]
    public List<string> Inclusions { get; set; } = [];

    [Display(Name = "Estimasi Pengerjaan")]
    [StringLength(100, ErrorMessage = "Estimasi pengerjaan maksimal 100 karakter.")]
    public string? DeliveryEstimate { get; set; }

    [Display(Name = "Batas Revisi")]
    [Range(0, 100, ErrorMessage = "Batas revisi harus antara 0 hingga 100.")]
    public int? RevisionLimit { get; set; }

    [Display(Name = "Garansi / Support (Hari)")]
    [Range(0, 3650, ErrorMessage = "Durasi support harus antara 0 hingga 3.650 hari.")]
    public int? SupportDurationDays { get; set; }

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; set; } = [];

    [Display(Name = "Deliverables")]
    [StringLength(20000, ErrorMessage = "Deliverables maksimal 20000 karakter.")]
    public string? Deliverables { get; set; }

    [Display(Name = "Syarat & Ketentuan")]
    [StringLength(20000, ErrorMessage = "Syarat & ketentuan maksimal 20000 karakter.")]
    public string? TermsAndConditions { get; set; }

    [Display(Name = "Email Kontak")]
    [EmailAddress(ErrorMessage = "Format email tidak valid.")]
    [StringLength(150, ErrorMessage = "Email maksimal 150 karakter.")]
    public string? ContactEmail { get; set; }

    [Display(Name = "Nomor HP / WhatsApp")]
    [StringLength(30, ErrorMessage = "Nomor HP maksimal 30 karakter.")]
    public string? ContactPhoneNumber { get; set; }

    [Display(Name = "Paket Unggulan")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Paling Populer")]
    public bool IsPopular { get; set; }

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

    [Display(Name = "Urutan Tampil")]
    [Range(0, 10000, ErrorMessage = "Urutan tampil harus antara 0 hingga 10.000.")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Status")]
    public bool? IsActive { get; set; }

    [Display(Name = "Foto Paket")]
    public IFormFile? ImageFile { get; set; }
}
