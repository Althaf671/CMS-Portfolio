using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Althaf.Web.Modules.Offerings.Common.Enums;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Offerings.Models;

public sealed record OfferingCategoryMetricResponse
{
    public int TotalServiceCount { get; init; }
    public int ServicesWithoutActivePackageCount { get; init; }
    public int ActivePackageCount { get; init; }
    public int ActiveScheduledPackageCount { get; init; }
    public int ActiveUnscheduledPackageCount { get; init; }
    public int InactivePackageCount { get; init; }
    public int TotalPackageInquiryCount { get; init; }
    public string? TopPackageName { get; init; }
}

public sealed record OfferingCategoryDetailResponse
{
    [Display(Name = "ID Jasa")]
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Terakhir Diubah")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [Display(Name = "Dibuat Pada")]
    public DateTimeOffset CreatedAt { get; init; }

    [Display(Name = "Nama Jasa")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Tagline")]
    public string Tagline { get; init; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    public string IconName { get; init; } = string.Empty;

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Meta Title")]
    public string MetaTitle { get; init; } = string.Empty;

    [Display(Name = "Meta Description")]
    public string MetaDescription { get; init; } = string.Empty;

    [Display(Name = "Harga Mulai")]
    public decimal? StartingPrice { get; init; }

    [Display(Name = "Estimasi Pengerjaan")]
    public string? DeliveryEstimate { get; init; }

    [Display(Name = "Label CTA")]
    public string? CtaLabel { get; init; }

    [Display(Name = "URL CTA")]
    public string? CtaUrl { get; init; }

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Target Audiens")]
    public string? TargetAudience { get; init; }

    [Display(Name = "Deskripsi")]
    public string Description { get; init; } = string.Empty;

    public FileMetadata Image { get; init; } = null!;

    [Display(Name = "Tipe Jasa")]
    public ServiceType Type { get; init; }

    [Display(Name = "Membutuhkan Jadwal")]
    public bool RequiresSchedule { get; init; }

    [Display(Name = "Urutan Tampil")]
    public int DisplayOrder { get; init; }

    [Display(Name = "Status Ketersediaan")]
    public bool IsActive { get; init; }

    // Computed / Formatted properties (formatting strictly in DTO)
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Gambar jasa {Name}.";
    public string StartingPriceFormatted =>
        StartingPrice.HasValue
            ? $"Rp {StartingPrice.Value.ToString("N0", new CultureInfo("id-ID"))}"
            : "-";
}

public sealed record OfferingCategoryLookupResponse
{
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Nama Jasa")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Tipe Jasa")]
    public ServiceType Type { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Membutuhkan Jadwal")]
    public bool RequiresSchedule { get; init; }

    [Display(Name = "Urutan Tampil")]
    public int DisplayOrder { get; init; }

    [Display(Name = "Status Ketersediaan")]
    public bool IsActive { get; init; }

    [Display(Name = "Dibuat Pada")]
    public DateTimeOffset CreatedAt { get; init; }
}

public sealed record class OfferingCategoryLookupListResponse
{
    public IReadOnlyList<OfferingCategoryLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}

public sealed record OfferingCategoryOptionResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}
