/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Common.Errors;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Events;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Portfolios.Domain.Entities;

internal sealed class PortfolioCategory : EntityBase
{
    /// <summary>Nama kategori yang ditampilkan.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Kode singkatan kategori (misal WEB, HRIS, LP).</summary>
    public string ShortCode { get; private set; } = string.Empty;

    /// <summary>Penanda unik kategori untuk URL.</summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>Urutan tampil kategori, nilai lebih kecil tampil lebih dulu.</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>Menentukan apakah kategori ditampilkan sebagai unggulan.</summary>
    public bool IsFeatured { get; private set; }

    /// <summary>Judul SEO untuk tag meta dan pratinjau tautan.</summary>
    public string MetaTitle { get; private set; } = string.Empty;

    /// <summary>Deskripsi SEO untuk mesin pencari dan pratinjau tautan.</summary>
    public string MetaDescription { get; private set; } = string.Empty;

    /// <summary>Ringkasan singkat satu kalimat untuk header atau card kategori.</summary>
    public string TagLine { get; private set; } = string.Empty;

    /// <summary>Nama ikon yang digunakan sebagai identitas visual kategori.</summary>
    public string IconName { get; private set; } = string.Empty;

    /// <summary>Teks lencana sorotan opsional (misal Terbaru, Unggulan).</summary>
    public string? BadgeText { get; private set; }

    /// <summary>Deskripsi kategori.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Metadata gambar sampul kategori.</summary>
    public FileMetadata Image { get; private set; } = null!;

    /// <summary>Menentukan apakah kategori ditampilkan di situs.</summary>
    public bool IsActive { get; private set; }

    /// <summary>ID kategori jasa (OfferingCategory) terkait secara opsional.</summary>
    public string? RelatedOfferingCategoryId { get; private set; }

    private PortfolioCategory() { }

    private PortfolioCategory(
        string id,
        string name,
        string shortCode,
        string slug,
        int displayOrder,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        string tagLine,
        string iconName,
        string? badgeText,
        string description,
        FileMetadata image,
        string? relatedOfferingCategoryId) : base(id)
    {
        Name = name;
        ShortCode = shortCode;
        Slug = slug;
        DisplayOrder = displayOrder;
        IsFeatured = isFeatured;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        TagLine = tagLine;
        IconName = iconName;
        BadgeText = badgeText;
        Description = description;
        Image = image;
        RelatedOfferingCategoryId = relatedOfferingCategoryId;
        IsActive = true;
    }

    public static Result<PortfolioCategory> Create(
        string name,
        string shortCode,
        string slug,
        int displayOrder,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        string tagLine,
        string iconName,
        string? badgeText,
        string description,
        FileMetadata image,
        string? relatedOfferingCategoryId)
    {
        var validation = Validate(displayOrder);
        if (validation.IsFailure)
            return Result<PortfolioCategory>.Failure(validation.Error);

        return Result<PortfolioCategory>.Success(
            new PortfolioCategory(
                id: Ulid.NewUlid().ToString(),
                name: name.Trim().ToPascalCaseWithSpaces(),
                shortCode: shortCode.Trim().ToUpperInvariant(),
                slug: slug.Trim().ToSlug(),
                displayOrder: displayOrder,
                isFeatured: isFeatured,
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
                tagLine: tagLine.Trim(),
                iconName: iconName.Trim().ToLowerInvariant(),
                badgeText: string.IsNullOrWhiteSpace(badgeText) ? null : badgeText.Trim().ToPascalCaseWithSpaces(),
                description: description.Trim(),
                image: image,
                relatedOfferingCategoryId: string.IsNullOrWhiteSpace(relatedOfferingCategoryId)
                    ? null
                    : relatedOfferingCategoryId.Trim()));
    }

    public Result Rename(string name)
    {
        name = name.Trim().ToPascalCaseWithSpaces();

        if (string.Equals(Name, name))
            return Result.Idempotance;

        Name = name;
        MarkAsUpdated();
        return Result.Success;
    }

    public Result ChangeShortCode(string shortCode)
    {
        shortCode = shortCode.Trim().ToUpperInvariant();

        if (string.Equals(ShortCode, shortCode))
            return Result.Idempotance;

        ShortCode = shortCode;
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

    public Result Reorder(int displayOrder)
    {
        if (displayOrder < 1)
            return Result.Failure(PortfolioCategoryError.DisplayOrderShouldAboveZero);

        if (DisplayOrder == displayOrder)
            return Result.Idempotance;

        DisplayOrder = displayOrder;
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
        if (!IsFeatured)
            return Result.Idempotance;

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

    public Result UpdateTagLine(string tagLine)
    {
        tagLine = tagLine.Trim();

        if (string.Equals(TagLine, tagLine))
            return Result.Idempotance;

        TagLine = tagLine;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result ChangeIconName(string iconName)
    {
        iconName = iconName.Trim();

        if (string.Equals(IconName, iconName))
            return Result.Idempotance;

        IconName = iconName;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateBadgeText(string? badgeText)
    {
        badgeText = string.IsNullOrWhiteSpace(badgeText) ? null : badgeText.Trim();

        if (string.Equals(BadgeText, badgeText))
            return Result.Idempotance;

        BadgeText = badgeText;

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

    public Result ChangeRelatedOfferingCategory(string? relatedOfferingCategoryId)
    {
        relatedOfferingCategoryId = string.IsNullOrWhiteSpace(relatedOfferingCategoryId)
            ? null
            : relatedOfferingCategoryId.Trim();

        if (string.Equals(RelatedOfferingCategoryId, relatedOfferingCategoryId))
            return Result.Idempotance;

        RelatedOfferingCategoryId = relatedOfferingCategoryId;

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

    public Result Activate()
    {
        if (IsActive)
            return Result.Idempotance;

        IsActive = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result Deactivate()
    {
        if (!IsActive)
            return Result.Idempotance;

        IsActive = false;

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

    private static Result Validate(int displayOrder)
    {
        if (displayOrder < 1)
            return Result.Failure(PortfolioCategoryError.DisplayOrderShouldAboveZero);

        return Result.Success;
    }
}
