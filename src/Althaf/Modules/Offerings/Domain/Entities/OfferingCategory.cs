using Althaf.Web.Modules.Offerings.Common.Enums;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Events;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Offerings.Domain.Entities;

internal sealed class OfferingCategory : EntityBase
{
    /// <summary>Nama kategori jasa yang ditampilkan.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Penanda unik kategori jasa untuk URL.</summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>Deskripsi kategori jasa (RichText JSON).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Kode singkatan kategori jasa (misal WEB, UIUX, APP).</summary>
    public string ShortCode { get; private set; } = string.Empty;

    /// <summary>Ringkasan singkat satu kalimat untuk tampilan card atau hero.</summary>
    public string Tagline { get; private set; } = string.Empty;

    /// <summary>Nama ikon yang digunakan sebagai identitas visual kategori.</summary>
    public string IconName { get; private set; } = string.Empty;

    /// <summary>Menentukan apakah kategori ini ditampilkan sebagai unggulan di halaman utama.</summary>
    public bool IsFeatured { get; private set; }

    /// <summary>Judul khusus SEO untuk tag meta dan pratinjau tautan.</summary>
    public string MetaTitle { get; private set; } = string.Empty;

    /// <summary>Deskripsi khusus SEO untuk mesin pencari dan pratinjau tautan.</summary>
    public string MetaDescription { get; private set; } = string.Empty;

    /// <summary>Estimasi harga mulai untuk kategori jasa ini.</summary>
    public decimal? StartingPrice { get; private set; }

    /// <summary>Perkiraan waktu pengerjaan jasa (misal 1–3 minggu).</summary>
    public string? DeliveryEstimate { get; private set; }

    /// <summary>Teks tombol aksi (Call to Action) khusus untuk kategori ini.</summary>
    public string? CtaLabel { get; private set; }

    /// <summary>Tautan tujuan tombol aksi (Call to Action) untuk kategori ini.</summary>
    public string? CtaUrl { get; private set; }

    /// <summary>Teks lencana sorotan promosi atau status (misal Populer, Baru).</summary>
    public string? BadgeText { get; private set; }

    /// <summary>Target audiens atau segmen klien yang paling sesuai untuk kategori ini.</summary>
    public string? TargetAudience { get; private set; }

    /// <summary>Metadata gambar sampul kategori jasa.</summary>
    public FileMetadata Image { get; private set; } = null!;

    /// <summary>Tipe kategori dasar jasa.</summary>
    public ServiceType Type { get; private set; }

    /// <summary>Menentukan apakah jasa ini membutuhkan penjadwalan tanggal atau sesi.</summary>
    public bool RequiresSchedule { get; private set; }

    /// <summary>Urutan tampil kategori jasa, nilai lebih kecil tampil lebih dulu.</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>Menentukan apakah kategori jasa tersedia dan ditampilkan di situs.</summary>
    public bool IsActive { get; private set; }

    private OfferingCategory() { }

    private OfferingCategory(
        string id,
        string name,
        string slug,
        string description,
        string shortCode,
        string tagline,
        string iconName,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        decimal? startingPrice,
        string? deliveryEstimate,
        string? ctaLabel,
        string? ctaUrl,
        string? badgeText,
        string? targetAudience,
        FileMetadata image,
        ServiceType type,
        bool requiresSchedule,
        int displayOrder) : base(id)
    {
        Name = name;
        Slug = slug;
        Description = description;
        ShortCode = shortCode;
        Tagline = tagline;
        IconName = iconName;
        IsFeatured = isFeatured;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        StartingPrice = startingPrice;
        DeliveryEstimate = deliveryEstimate;
        CtaLabel = ctaLabel;
        CtaUrl = ctaUrl;
        BadgeText = badgeText;
        TargetAudience = targetAudience;
        Image = image;
        Type = type;
        RequiresSchedule = requiresSchedule;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public static Result<OfferingCategory> Create(
        string name,
        string slug,
        string description,
        string shortCode,
        string tagline,
        string iconName,
        bool isFeatured,
        string metaTitle,
        string metaDescription,
        decimal? startingPrice,
        string? deliveryEstimate,
        string? ctaLabel,
        string? ctaUrl,
        string? badgeText,
        string? targetAudience,
        FileMetadata image,
        ServiceType type,
        bool requiresSchedule,
        int displayOrder)
    {
        return Result<OfferingCategory>.Success(
            new OfferingCategory(
                id: Ulid.NewUlid().ToString(),
                name: name.Trim().ToPascalCaseWithSpaces(),
                slug: slug.Trim().ToSlug(),
                description: description.Trim(),
                shortCode: shortCode.Trim().ToUpperInvariant(),
                tagline: tagline.Trim(),
                iconName: iconName.Trim().ToLowerInvariant(),
                isFeatured: isFeatured,
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
                startingPrice: startingPrice,
                deliveryEstimate: string.IsNullOrWhiteSpace(deliveryEstimate)
                    ? null : deliveryEstimate.Trim(),
                ctaLabel: string.IsNullOrWhiteSpace(ctaLabel)
                    ? null : ctaLabel.Trim(),
                ctaUrl: string.IsNullOrWhiteSpace(ctaUrl)
                    ? null : ctaUrl.Trim(),
                badgeText: string.IsNullOrWhiteSpace(badgeText)
                    ? null : badgeText.Trim(),
                targetAudience: string.IsNullOrWhiteSpace(targetAudience)
                    ? null : targetAudience.Trim(),
                image: image,
                type: type,
                requiresSchedule: requiresSchedule,
                displayOrder: displayOrder));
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

    public Result ChangeSlug(string slug)
    {
        slug = slug.Trim().ToSlug();

        if (string.Equals(Slug, slug))
            return Result.Idempotance;

        Slug = slug;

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

    public Result ChangeShortCode(string shortCode)
    {
        shortCode = shortCode.Trim().ToUpperInvariant();

        if (string.Equals(ShortCode, shortCode))
            return Result.Idempotance;

        ShortCode = shortCode;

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

    public Result ChangeIconName(string iconName)
    {
        iconName = iconName.Trim();

        if (string.Equals(IconName, iconName))
            return Result.Idempotance;

        IconName = iconName;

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

    public Result UpdateStartingPrice(decimal? startingPrice)
    {
        if (StartingPrice == startingPrice)
            return Result.Idempotance;

        StartingPrice = startingPrice;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDeliveryEstimate(string? deliveryEstimate)
    {
        deliveryEstimate = string.IsNullOrWhiteSpace(deliveryEstimate)
            ? null
            : deliveryEstimate.Trim();

        if (string.Equals(DeliveryEstimate, deliveryEstimate))
            return Result.Idempotance;

        DeliveryEstimate = deliveryEstimate;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateCta(string? ctaLabel, string? ctaUrl)
    {
        ctaLabel = string.IsNullOrWhiteSpace(ctaLabel)
            ? null
            : ctaLabel.Trim();

        ctaUrl = string.IsNullOrWhiteSpace(ctaUrl)
            ? null
            : ctaUrl.Trim();

        if (string.Equals(CtaLabel, ctaLabel) && string.Equals(CtaUrl, ctaUrl))
            return Result.Idempotance;

        CtaLabel = ctaLabel;
        CtaUrl = ctaUrl;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateBadgeText(string? badgeText)
    {
        badgeText = string.IsNullOrWhiteSpace(badgeText)
            ? null
            : badgeText.Trim();

        if (string.Equals(BadgeText, badgeText))
            return Result.Idempotance;

        BadgeText = badgeText;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTargetAudience(string? targetAudience)
    {
        targetAudience = string.IsNullOrWhiteSpace(targetAudience)
            ? null
            : targetAudience.Trim();

        if (string.Equals(TargetAudience, targetAudience))
            return Result.Idempotance;

        TargetAudience = targetAudience;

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

    public Result ChangeType(ServiceType newType)
    {
        if (Type == newType)
            return Result.Idempotance;

        Type = newType;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result RequireSchedule()
    {
        if (RequiresSchedule)
            return Result.Idempotance;

        RequiresSchedule = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UnrequireSchedule()
    {
        if (!RequiresSchedule)
            return Result.Idempotance;

        RequiresSchedule = false;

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
}
