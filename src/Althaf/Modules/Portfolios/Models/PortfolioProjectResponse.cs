using System.ComponentModel.DataAnnotations;
using Althaf.Web.Attributes;
using Althaf.Web.Modules.Portfolios.Common.Enums;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Portfolios.Models;

public sealed record PortfolioProjectDetailResponse
{
    [Display(Name = "ID Projek Portfolio")]
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Terakhir Diubah")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset? UpdatedAt { get; init; }

    [Display(Name = "Dibuat Pada")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset PublishedAt => CreatedAt;

    [Display(Name = "Judul Projek")]
    public string Title { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Tagline")]
    public string Tagline { get; init; } = string.Empty;

    [Display(Name = "Klien")]
    public string? ClientName { get; init; }

    [Display(Name = "Peran")]
    public string Role { get; init; } = string.Empty;

    [Display(Name = "Tech Stack")]
    public List<string> TechStack { get; init; } = [];

    [Display(Name = "Live / Repo URL")]
    public Uri? LiveOrRepoUrl { get; init; }

    [Display(Name = "Mulai")]
    public DateOnly? StartedAt { get; init; }

    [Display(Name = "Selesai")]
    public DateOnly? CompletedAt { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Meta Title")]
    public string MetaTitle { get; init; } = string.Empty;

    [Display(Name = "Meta Description")]
    public string MetaDescription { get; init; } = string.Empty;

    [Display(Name = "Deskripsi")]
    public string Description { get; init; } = string.Empty;

    [Display(Name = "Status Projek")]
    public ProjectStatus Status { get; init; }

    [Display(Name = "Case Study")]
    public string? CaseStudy { get; init; }

    [Display(Name = "Key Features")]
    public string? KeyFeatures { get; init; }

    [Display(Name = "Video Demo URL")]
    public Uri? VideoDemoUrl { get; init; }

    public FileMetadata Image { get; init; } = null!;

    [Display(Name = "Status Publikasi")]
    public bool IsPublished { get; init; }

    [Display(Name = "Urutan Tampil")]
    [ExcludeDisplayNameFromPublic]
    public int DisplayOrder { get; init; }

    public int ViewCount { get; init; }

    [Display(Name = "ID Kategori")]
    [ExcludeDisplayNameFromPublic]
    public string PortfolioCategoryId { get; init; } = string.Empty;

    [Display(Name = "Kategori")]
    public string PortfolioCategoryName { get; init; } = string.Empty;

    // Computed properties
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Gambar portfolio {Title}.";
    public string TechStackJoined => string.Join(", ", TechStack);

    [Display(Name = "Jumlah Dilihat")]
    [ExcludeDisplayNameFromPublic]
    public string ViewCountFormatted => $"{ViewCount}x";
}

public sealed record PortfolioProjectLookupResponse
{
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Slug")]
    public string Slug { get; init; } = string.Empty;

    [Display(Name = "Judul Projek")]
    public string Title { get; init; } = string.Empty;

    public FileMetadata Image { get; init; } = null!;

    [Display(Name = "Kategori")]
    public string PortfolioCategoryName { get; init; } = string.Empty;
    public string PortfolioCategoryId { get; init; } = string.Empty;

    [Display(Name = "Status Projek")]
    public ProjectStatus Status { get; init; }

    [Display(Name = "Unggulan")]
    public bool IsFeatured { get; init; }

    [Display(Name = "Urutan Tampil")]
    [ExcludeDisplayNameFromPublic]
    public int DisplayOrder { get; init; }

    public int ViewCount { get; init; }

    [Display(Name = "Status Publikasi")]
    public bool IsPublished { get; init; }

    [Display(Name = "Dibuat Pada")]
    [ExcludeDisplayNameFromPublic]
    public DateTimeOffset CreatedAt { get; init; }

    // Computed properties
    public string ImageUrl => Image?.Url.ToString() ?? string.Empty;
    public string ImageAltText => $"Gambar portfolio {Title}.";

    [Display(Name = "Jumlah Dilihat")]
    [ExcludeDisplayNameFromPublic]
    public string ViewCountFormatted => $"{ViewCount}x";
}

public sealed record class PortfolioProjectLookupListResponse
{
    public IReadOnlyList<PortfolioProjectLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}
