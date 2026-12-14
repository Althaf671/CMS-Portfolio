using System.ComponentModel.DataAnnotations;
using Althaf.Web.Attributes;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Helpers;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Offerings.Models;

public sealed record OfferingServiceDetailResponse
{
    [Display(Name = "ID Paket")]
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Terakhir Diubah")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset? UpdatedAt { get; init; }

    [Display(Name = "Dibuat Pada")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset CreatedAt { get; init; }

    [Display(Name = "Nama Jasa")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Tagline")]
    public string Tagline { get; init; } = string.Empty;

    [Display(Name = "Deskripsi")]
    public string Description { get; init; } = string.Empty;

    public FileMetadata Image { get; init; } = null!;

    public Money Price { get; init; } = null!;

    [Display(Name = "Durasi Paket")]
    public int? DurationInMinutes { get; init; }

    public int? MaxParticipant { get; init; }

    [Display(Name = "Fasilitas")]
    public List<string> Inclusions { get; init; } = [];

    [Display(Name = "Estimasi Pengerjaan")]
    public string? DeliveryEstimate { get; init; }

    [Display(Name = "Batas Revisi")]
    public int? RevisionLimit { get; init; }

    [Display(Name = "Garansi / Support")]
    public int? SupportDurationDays { get; init; }

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; init; } = [];

    [Display(Name = "Deliverables")]
    public string? Deliverables { get; init; }

    [Display(Name = "Syarat & Ketentuan")]
    public string? TermsAndConditions { get; init; }

    [Display(Name = "Email Kontak")]
    public string? ContactEmail { get; init; }

    public string? ContactPhoneNumber { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Populer")]
    public bool IsPopular { get; init; }

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Meta Title")]
    public string MetaTitle { get; init; } = string.Empty;

    [Display(Name = "Meta Description")]
    public string MetaDescription { get; init; } = string.Empty;

    [Display(Name = "Urutan Tampil")]
    [ExcludeDisplayNameFromPublic]
    public int DisplayOrder { get; init; }

    [Display(Name = "Status")]
    public bool IsActive { get; init; }

    public int OpenedCount { get; init; }

    [Display(Name = "ID Jasa")]
    [ExcludeDisplayNameFromPublic]
    public string OfferingCategoryId { get; init; } = string.Empty;

    [Display(Name = "Jasa")]
    public string OfferingCategoryName { get; init; } = string.Empty;

    // Computed & Formatted properties (strictly formatted in DTO)
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Gambar paket {Name}.";
    public string TechStackJoined => string.Join(", ", TechStack);

    [Display(Name = "Nomor Kontak")]
    public string ContactPhoneNumberFormatted =>
        string.IsNullOrWhiteSpace(ContactPhoneNumber)
            ? "-"
            : ContactPhoneNumber.FormatIndonesianPhoneNumber();

    public string ContactWhatsAppNumber => ContactPhoneNumber.ToWhatsAppNumber();

    [Display(Name = "Batas Revisi")]
    public string RevisionLimitFormatted =>
        RevisionLimit is null or 0
            ? "Tidak terbatas"
            : $"{RevisionLimit}x revisi";

    [Display(Name = "Garansi / Support")]
    public string SupportDurationFormatted =>
        SupportDurationDays is null or 0
            ? "-"
            : $"{SupportDurationDays} hari";

    [Display(Name = "Batas Maksimal Peserta")]
    public string MaxParticipantFormatted =>
        MaxParticipant is null or 0
            ? "Belum ditentukan"
            : $"{MaxParticipant} peserta";

    [Display(Name = "Harga Paket")]
    public string PriceFormatted => NumberFormatter
        .ToFormattedMoney(
            Price.Currency,
            Price.Amount);

    [Display(Name = "Jumlah Kunjungan")]
    [ExcludeDisplayNameFromPublic]
    public string OpenedCountFormatted =>
        OpenedCount is 0
            ? "Belum ada pengunjung"
            : $"{OpenedCount} kunjungan";
}

public sealed record OfferingServiceLookupResponse
{
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Nama Jasa")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Jasa")]
    public string OfferingCategoryName { get; init; } = string.Empty;

    public Money Price { get; init; } = null!;

    public int? DurationInMinutes { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Populer")]
    public bool IsPopular { get; init; }

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Urutan Tampil")]
    [ExcludeDisplayNameFromPublic]
    public int DisplayOrder { get; init; }

    [Display(Name = "Status")]
    public bool IsActive { get; init; }

    public int OpenedCount { get; init; }

    // Computed properties
    [Display(Name = "Harga Paket")]
    public string PriceFormatted => NumberFormatter
        .ToFormattedMoney(
            Price.Currency,
            Price.Amount);

    [Display(Name = "Jumlah Kunjungan")]
    [ExcludeDisplayNameFromPublic]
    public string OpenedCountFormatted =>
        OpenedCount is 0
            ? "Belum ada pengunjung"
            : $"{OpenedCount} kunjungan";
}

public sealed record class OfferingServiceLookupListResponse
{
    public IReadOnlyList<OfferingServiceLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}
