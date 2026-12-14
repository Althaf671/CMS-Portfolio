using System.ComponentModel.DataAnnotations;
using Althaf.Web.Attributes;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Portfolios.Models;

public sealed record PortfolioMetricResponse
{
    public int TotalItemCount { get; init; }
    public int ItemsThisMonthCount { get; init; }
    public int PublishedItemCount { get; init; }
    public int DraftItemCount { get; init; }
    public int ActiveCategoryCount { get; init; }
    public int EmptyActiveCategoryCount { get; init; }
}

public sealed record PortfolioCategoryDetailResponse
{
    [Display(Name = "ID Kategori")]
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Terakhir Diubah")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset? UpdatedAt { get; init; }

    [Display(Name = "Dibuat Pada")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset CreatedAt { get; init; }

    [Display(Name = "Nama Kategori")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Urutan")]
    public int DisplayOrder { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Meta Title")]
    public string MetaTitle { get; init; } = string.Empty;

    [Display(Name = "Meta Description")]
    public string MetaDescription { get; init; } = string.Empty;

    [Display(Name = "Tagline")]
    public string TagLine { get; init; } = string.Empty;

    [Display(Name = "Nama Ikon")]
    public string IconName { get; init; } = string.Empty;

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Deskripsi")]
    public string Description { get; init; } = string.Empty;

    public FileMetadata Image { get; init; } = null!;

    [Display(Name = "Status")]
    public bool IsActive { get; init; }

    public string? RelatedOfferingCategoryId { get; init; }

    [Display(Name = "Jasa Terkait")]
    public string? RelatedOfferingCategoryName { get; init; }

    // Computed properties
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Thumbnail kategori {Name}.";
}

public sealed record PortfolioCategoryLookupResponse
{
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Nama Kategori")]
    public string Name { get; init; } = string.Empty;

    [Display(Name = "Kode")]
    public string ShortCode { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Urutan")]
    public int DisplayOrder { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Lencana")]
    public string? BadgeText { get; init; }

    [Display(Name = "Status")]
    public bool IsActive { get; init; }

    [Display(Name = "Jasa Terkait")]
    public string? RelatedOfferingCategoryName { get; init; }

    public FileMetadata Image { get; init; } = null!;

    [Display(Name = "Dibuat Pada")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset? UpdatedAt { get; init; }

    // Computed properties
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Thumbnail kategori {Name}.";
}

public sealed record PortfolioCategoryLookupListResponse
{
    public IReadOnlyList<PortfolioCategoryLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}

public sealed record PortfolioCategoryOptionResponse
{
    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
}
