/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Common.Enums;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Events;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Portfolios.Domain.Entities;

internal sealed class PortfolioProject : EntityBase
{
    /// <summary>Judul projek yang ditampilkan.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Penanda unik projek untuk URL.</summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>Ringkasan singkat satu kalimat untuk card atau hero projek.</summary>
    public string Tagline { get; private set; } = string.Empty;

    /// <summary>Nama klien atau organisasi pemilik projek.</summary>
    public string? ClientName { get; private set; }

    /// <summary>Peran spesifik dalam pengerjaan projek.</summary>
    public string Role { get; private set; } = string.Empty;

    /// <summary>Daftar teknologi yang digunakan dalam projek.</summary>
    public List<string> TechStack { get; private set; } = [];

    /// <summary>Tautan demo langsung atau repositori kode projek.</summary>
    public Uri? LiveOrRepoUrl { get; private set; }

    /// <summary>Tanggal mulai pengerjaan projek.</summary>
    public DateOnly? StartedAt { get; private set; }

    /// <summary>Tanggal selesai pengerjaan projek.</summary>
    public DateOnly? CompletedAt { get; private set; }

    /// <summary>Menentukan apakah projek ditampilkan sebagai unggulan.</summary>
    public bool IsFeatured { get; private set; }

    /// <summary>Judul SEO untuk tag meta dan pratinjau tautan.</summary>
    public string MetaTitle { get; private set; } = string.Empty;

    /// <summary>Deskripsi SEO untuk mesin pencari dan pratinjau tautan.</summary>
    public string MetaDescription { get; private set; } = string.Empty;

    /// <summary>Deskripsi projek (RichText JSON).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Status pengerjaan projek.</summary>
    public ProjectStatus Status { get; private set; }

    /// <summary>Studi kasus projek (RichText JSON).</summary>
    public string? CaseStudy { get; private set; }

    /// <summary>Fitur utama projek (RichText JSON).</summary>
    public string? KeyFeatures { get; private set; }

    /// <summary>Tautan video demo projek.</summary>
    public Uri? VideoDemoUrl { get; private set; }

    /// <summary>Metadata gambar projek.</summary>
    public FileMetadata Image { get; private set; } = null!;

    /// <summary>Menentukan apakah projek sudah diterbitkan dan tampil di situs.</summary>
    public bool IsPublished { get; private set; }

    /// <summary>Urutan tampil projek, nilai lebih kecil tampil lebih dulu.</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>Jumlah projek ini dilihat pengunjung.</summary>
    public int ViewCount { get; private set; }

    public string? RelatedOfferingServiceId { get; private set; }

    /// <summary>Id kategori portofolio tempat projek ini berada.</summary>
    public string PortfolioCategoryId { get; private set; } = string.Empty;

    private PortfolioProject() { }

    private PortfolioProject(
        string id,
        string title,
        string slug,
        string tagline,
        string? clientName,
        string role,
        List<string> techStack,
        Uri? liveOrRepoUrl,
        DateOnly? startedAt,
        DateOnly? completedAt,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        string description,
        ProjectStatus status,
        string? caseStudy,
        string? keyFeatures,
        Uri? videoDemoUrl,
        FileMetadata image,
        int displayOrder,
        string portfolioCategoryId) : base(id)
    {
        Title = title;
        Slug = slug;
        Tagline = tagline;
        ClientName = clientName;
        Role = role;
        TechStack = techStack;
        LiveOrRepoUrl = liveOrRepoUrl;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        IsFeatured = isFeatured;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        Description = description;
        Status = status;
        CaseStudy = caseStudy;
        KeyFeatures = keyFeatures;
        VideoDemoUrl = videoDemoUrl;
        Image = image;
        IsPublished = true;
        DisplayOrder = displayOrder;
        ViewCount = 0;
        PortfolioCategoryId = portfolioCategoryId;
    }

    public static Result<PortfolioProject> Create(
        string title,
        string slug,
        string tagline,
        string? clientName,
        string role,
        List<string> techStack,
        Uri? liveOrRepoUrl,
        DateOnly? startedAt,
        DateOnly? completedAt,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        string description,
        ProjectStatus status,
        string? caseStudy,
        string? keyFeatures,
        Uri? videoDemoUrl,
        FileMetadata image,
        int displayOrder,
        string portfolioCategoryId)
    {
        var validation = Validate();
        if (validation.IsFailure)
            return Result<PortfolioProject>.Failure(validation.Error);

        return Result<PortfolioProject>.Success(
            new PortfolioProject(
                id: Ulid.NewUlid().ToString(),
                title: title.Trim().ToPascalCaseWithSpaces(),
                slug: slug.Trim().ToSlug(),
                tagline: tagline.Trim(),
                clientName: string.IsNullOrWhiteSpace(clientName) ? null : clientName.Trim(),
                role: role.Trim(),
                techStack: NormalizeTechStack(techStack),
                liveOrRepoUrl: liveOrRepoUrl,
                startedAt: startedAt,
                completedAt: completedAt,
                isFeatured: isFeatured,
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
                description: description.Trim(),
                status: status,
                caseStudy: string.IsNullOrWhiteSpace(caseStudy) ? null : caseStudy.Trim(),
                keyFeatures: string.IsNullOrWhiteSpace(keyFeatures) ? null : keyFeatures.Trim(),
                videoDemoUrl: videoDemoUrl,
                image: image,
                displayOrder: displayOrder,
                portfolioCategoryId: portfolioCategoryId));
    }

    public Result ChangeTitle(string title)
    {
        title = title.Trim().ToPascalCaseWithSpaces();

        if (string.Equals(Title, title))
            return Result.Idempotance;

        Title = title;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeSlug(string slug)
    {
        slug = slug.Trim().ToSlug();

        if (string.Equals(Slug, slug))
            return Result.Idempotance;

        Slug = slug;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTagline(string tagline)
    {
        tagline = tagline.Trim();

        if (string.Equals(Tagline, tagline))
            return Result.Idempotance;

        Tagline = tagline;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateClientName(string? clientName)
    {
        clientName = string.IsNullOrWhiteSpace(clientName) ? null : clientName.Trim();

        if (string.Equals(ClientName, clientName))
            return Result.Idempotance;

        ClientName = clientName;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateRole(string role)
    {
        role = role.Trim();

        if (string.Equals(Role, role))
            return Result.Idempotance;

        Role = role;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTechStack(List<string> techStack)
    {
        var normalized = NormalizeTechStack(techStack);

        if (TechStack.SequenceEqual(normalized))
            return Result.Idempotance;

        TechStack = normalized;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeLiveOrRepoUrl(Uri? liveOrRepoUrl)
    {
        if (Equals(LiveOrRepoUrl, liveOrRepoUrl))
            return Result.Idempotance;

        LiveOrRepoUrl = liveOrRepoUrl;
        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTimeline(DateOnly? startedAt, DateOnly? completedAt)
    {
        if (StartedAt == startedAt
            && CompletedAt == completedAt)
            return Result.Idempotance;

        StartedAt = startedAt;

        CompletedAt = completedAt;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result MarkAsFeatured()
    {
        if (IsFeatured)
            return Result.Idempotance;

        IsFeatured = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UnmarkAsFeatured()
    {
        if (!IsFeatured) return
            Result.Idempotance;

        IsFeatured = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateMetaTitle(string metaTitle)
    {
        metaTitle = metaTitle.Trim();

        if (string.Equals(MetaTitle, metaTitle))
            return Result.Idempotance;

        MetaTitle = metaTitle;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateMetaDescription(string metaDescription)
    {
        metaDescription = metaDescription.Trim();

        if (string.Equals(MetaDescription, metaDescription))
            return Result.Idempotance;

        MetaDescription = metaDescription;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDescription(string description)
    {
        description = description.Trim();

        if (string.Equals(Description, description))
            return Result.Idempotance;

        Description = description;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeStatus(ProjectStatus status)
    {
        if (Status == status)
            return Result.Idempotance;

        Status = status;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateCaseStudy(string? caseStudy)
    {
        caseStudy = string.IsNullOrWhiteSpace(caseStudy)
            ? null
            : caseStudy.Trim();

        if (string.Equals(CaseStudy, caseStudy))
            return Result.Idempotance;

        CaseStudy = caseStudy;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateKeyFeatures(string? keyFeatures)
    {
        keyFeatures = string.IsNullOrWhiteSpace(keyFeatures)
            ? null
            : keyFeatures.Trim();

        if (string.Equals(KeyFeatures, keyFeatures))
            return Result.Idempotance;

        KeyFeatures = keyFeatures;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeVideoDemoUrl(Uri? videoDemoUrl)
    {
        if (Equals(VideoDemoUrl, videoDemoUrl))
            return Result.Idempotance;

        VideoDemoUrl = videoDemoUrl;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeCoverImage(FileMetadata newImage)
    {
        if (Image.Equals(newImage))
            return Result.Idempotance;

        RaiseEvent(new FileMarkedForDeletionEvent(Image.PublicId));
        Image = newImage;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Publish()
    {
        if (IsPublished)
            return Result.Idempotance;

        IsPublished = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Unpublish()
    {
        if (!IsPublished)
            return Result.Idempotance;

        IsPublished = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Reorder(int displayOrder)
    {
        if (DisplayOrder == displayOrder)
            return Result.Idempotance;

        DisplayOrder = displayOrder;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result RecordView()
    {
        ViewCount += 1;
        return Result.Success;
    }

    public Result MoveToCategory(string portfolioCategoryId)
    {
        if (string.Equals(PortfolioCategoryId, portfolioCategoryId))
            return Result.Idempotance;

        PortfolioCategoryId = portfolioCategoryId;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Delete()
    {
        if (IsDeleted && DeletedAt is not null)
            return Result.Idempotance;

        MarkAsDeleted();
        RaiseEvent(new FileMarkedForDeletionEvent(Image.PublicId));

        return Result.Success;
    }

    private static List<string> NormalizeTechStack(List<string>? items)
        => items?
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];

    private static Result Validate() => Result.Success;
}
