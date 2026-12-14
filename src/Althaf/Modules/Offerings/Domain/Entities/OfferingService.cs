using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Events;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.Modules.Offerings.Domain.Entities;

internal sealed class OfferingService : EntityBase
{
    /// <summary>Nama jasa jasa yang ditampilkan.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Kode singkatan paket jasa (misal LP-STD, ECOM-PRO).</summary>
    public string ShortCode { get; private set; } = string.Empty;

    /// <summary>Penanda unik paket untuk URL.</summary>
    public string Slug { get; private set; } = string.Empty;

    /// <summary>Ringkasan singkat satu kalimat untuk card paket.</summary>
    public string Tagline { get; private set; } = string.Empty;

    /// <summary>Deskripsi paket (RichText JSON).</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Metadata gambar paket.</summary>
    public FileMetadata Image { get; private set; } = null!;

    /// <summary>Harga paket saat ini.</summary>
    public Money Price { get; private set; } = null!;

    /// <summary>Durasi sesi dalam menit, opsional.</summary>
    public int? DurationInMinutes { get; private set; }

    /// <summary>Jumlah peserta maksimal, opsional.</summary>
    public int? MaxParticipant { get; private set; }

    /// <summary>Daftar fasilitas yang termasuk dalam paket.</summary>
    public List<string> Inclusions { get; private set; } = [];

    /// <summary>Estimasi waktu pengerjaan paket (misal 2–4 minggu).</summary>
    public string? DeliveryEstimate { get; private set; }

    /// <summary>Batas jumlah revisi yang termasuk dalam paket.</summary>
    public int? RevisionLimit { get; private set; }

    /// <summary>Durasi dukungan/garansi purna jual dalam hari.</summary>
    public int? SupportDurationDays { get; private set; }

    /// <summary>Daftar teknologi yang digunakan untuk paket ini.</summary>
    public List<string> TechStack { get; private set; } = [];

    /// <summary>Daftar hasil serah terima (deliverables) paket (RichText JSON).</summary>
    public string? Deliverables { get; private set; }

    /// <summary>Syarat dan ketentuan khusus paket (RichText JSON).</summary>
    public string? TermsAndConditions { get; private set; }

    /// <summary>Alamat email kontak yang dapat dihubungi untuk paket ini.</summary>
    public string? ContactEmail { get; private set; }

    /// <summary>Nomor telepon/WhatsApp yang dapat dihubungi untuk paket ini.</summary>
    public string? ContactPhoneNumber { get; private set; }

    /// <summary>Menentukan apakah paket ditampilkan sebagai unggulan.</summary>
    public bool IsFeatured { get; private set; }

    /// <summary>Menentukan apakah paket ditandai sebagai paling populer.</summary>
    public bool IsPopular { get; private set; }

    /// <summary>Teks lencana sorotan promosi (misal Best Value, Hemat 20%).</summary>
    public string? BadgeText { get; private set; }

    /// <summary>Judul SEO untuk tag meta dan pratinjau tautan.</summary>
    public string MetaTitle { get; private set; } = string.Empty;

    /// <summary>Deskripsi SEO untuk mesin pencari dan pratinjau tautan.</summary>
    public string MetaDescription { get; private set; } = string.Empty;

    /// <summary>Urutan tampil paket dalam satu kategori jasa.</summary>
    public int DisplayOrder { get; private set; }

    /// <summary>Menentukan apakah paket tersedia untuk dipilih pelanggan.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Jumlah paket ini dibuka atau dilihat pengunjung.</summary>
    public int OpenedCount { get; private set; }

    /// <summary>Id kategori jasa induk tempat paket ini berada.</summary>
    public string OfferingCategoryId { get; private set; } = string.Empty;

    private OfferingService() { }

    private OfferingService(
        string id,
        string offeringCategoryId,
        string name,
        string shortCode,
        string slug,
        string tagline,
        string description,
        FileMetadata image,
        Money price,
        int? durationInMinutes,
        int? maxParticipant,
        List<string> inclusions,
        string? deliveryEstimate,
        int? revisionLimit,
        int? supportDurationDays,
        List<string> techStack,
        string? deliverables,
        string? termsAndConditions,
        string? contactEmail,
        string? contactPhoneNumber,
        bool isFeatured,
        bool isPopular,
        string? badgeText,
        string metaTitle,
        string metaDescription,
        int displayOrder) : base(id)
    {
        OfferingCategoryId = offeringCategoryId;
        Name = name;
        ShortCode = shortCode;
        Slug = slug;
        Tagline = tagline;
        Description = description;
        Image = image;
        Price = price;
        DurationInMinutes = durationInMinutes;
        MaxParticipant = maxParticipant;
        Inclusions = inclusions;
        DeliveryEstimate = deliveryEstimate;
        RevisionLimit = revisionLimit;
        SupportDurationDays = supportDurationDays;
        TechStack = techStack;
        Deliverables = deliverables;
        TermsAndConditions = termsAndConditions;
        ContactEmail = contactEmail;
        ContactPhoneNumber = contactPhoneNumber;
        IsFeatured = isFeatured;
        IsPopular = isPopular;
        BadgeText = badgeText;
        MetaTitle = metaTitle;
        MetaDescription = metaDescription;
        DisplayOrder = displayOrder;
        IsActive = true;
        OpenedCount = 0;
    }

    public static Result<OfferingService> Create(
        string offeringCategoryId,
        string name,
        string shortCode,
        string slug,
        string tagline,
        string description,
        FileMetadata image,
        Money price,
        int? durationInMinutes,
        int? maxParticipant,
        List<string> inclusions,
        string? deliveryEstimate,
        int? revisionLimit,
        int? supportDurationDays,
        List<string> techStack,
        string? deliverables,
        string? termsAndConditions,
        string? contactEmail,
        string? contactPhoneNumber,
        bool isFeatured,
        bool isPopular,
        string? badgeText,
        string metaTitle,
        string metaDescription,
        int displayOrder)
    {
        return Result<OfferingService>.Success(
            new OfferingService(
                id: Ulid.NewUlid().ToString(),
                offeringCategoryId: offeringCategoryId,
                name: name.Trim().ToPascalCaseWithSpaces(),
                shortCode: shortCode.Trim().ToUpperInvariant(),
                slug: slug.Trim().ToSlug(),
                tagline: tagline.Trim(),
                description: description.Trim(),
                image: image,
                price: price,
                durationInMinutes: durationInMinutes,
                maxParticipant: maxParticipant,
                inclusions: NormalizeList(inclusions),
                deliveryEstimate: NormalizeOptional(deliveryEstimate),
                revisionLimit: revisionLimit,
                supportDurationDays: supportDurationDays,
                techStack: NormalizeList(techStack),
                deliverables: NormalizeOptional(deliverables),
                termsAndConditions: NormalizeOptional(termsAndConditions),
                contactEmail: NormalizeOptional(contactEmail),
                contactPhoneNumber: string.IsNullOrWhiteSpace(contactPhoneNumber)
                    ? null
                    : contactPhoneNumber.ToIndonesianPhoneNumber(),
                isFeatured: isFeatured,
                isPopular: isPopular,
                badgeText: NormalizeOptional(badgeText),
                metaTitle: metaTitle.Trim(),
                metaDescription: metaDescription.Trim(),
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

    public Result UpdateTagline(string tagline)
    {
        tagline = tagline.Trim();

        if (string.Equals(Tagline, tagline))
            return Result.Idempotance;

        Tagline = tagline;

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

    public Result ChangeCoverImage(FileMetadata newImage)
    {
        if (Image.Equals(newImage))
            return Result.Idempotance;

        RaiseEvent(new FileMarkedForDeletionEvent(Image.PublicId));
        Image = newImage;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdatePrice(Money newPrice)
    {
        if (Price.Equals(newPrice))
            return Result.Idempotance;

        Price = newPrice;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDuration(int? durationInMinutes)
    {
        if (DurationInMinutes == durationInMinutes)
            return Result.Idempotance;

        DurationInMinutes = durationInMinutes;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateMaxParticipant(int? maxParticipant)
    {
        if (MaxParticipant == maxParticipant)
            return Result.Idempotance;

        MaxParticipant = maxParticipant;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateInclusions(List<string> inclusions)
    {
        var normalized = NormalizeList(inclusions);

        if (Inclusions.SequenceEqual(normalized))
            return Result.Idempotance;

        Inclusions = normalized;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDeliveryEstimate(string? deliveryEstimate)
    {
        deliveryEstimate = NormalizeOptional(deliveryEstimate);

        if (string.Equals(DeliveryEstimate, deliveryEstimate))
            return Result.Idempotance;

        DeliveryEstimate = deliveryEstimate;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateRevisionLimit(int? revisionLimit)
    {
        if (RevisionLimit == revisionLimit)
            return Result.Idempotance;

        RevisionLimit = revisionLimit;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateSupportDuration(int? supportDurationDays)
    {
        if (SupportDurationDays == supportDurationDays)
            return Result.Idempotance;

        SupportDurationDays = supportDurationDays;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTechStack(List<string> techStack)
    {
        var normalized = NormalizeList(techStack);

        if (TechStack.SequenceEqual(normalized))
            return Result.Idempotance;

        TechStack = normalized;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateDeliverables(string? deliverables)
    {
        deliverables = NormalizeOptional(deliverables);

        if (string.Equals(Deliverables, deliverables))
            return Result.Idempotance;

        Deliverables = deliverables;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateTermsAndConditions(string? termsAndConditions)
    {
        termsAndConditions = NormalizeOptional(termsAndConditions);

        if (string.Equals(TermsAndConditions, termsAndConditions))
            return Result.Idempotance;

        TermsAndConditions = termsAndConditions;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateContactInfo(string? contactEmail, string? contactPhoneNumber)
    {
        contactEmail = NormalizeOptional(contactEmail);

        contactPhoneNumber = string.IsNullOrWhiteSpace(contactPhoneNumber)
            ? null
            : contactPhoneNumber.ToIndonesianPhoneNumber();

        if (string.Equals(ContactEmail, contactEmail)
            && string.Equals(ContactPhoneNumber, contactPhoneNumber))
            return Result.Idempotance;

        ContactEmail = contactEmail;
        ContactPhoneNumber = contactPhoneNumber;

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

    public Result MarkAsPopular()
    {
        if (IsPopular)
            return Result.Idempotance;

        IsPopular = true;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UnmarkAsPopular()
    {
        if (!IsPopular)
            return Result.Idempotance;

        IsPopular = false;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result UpdateBadgeText(string? badgeText)
    {
        badgeText = NormalizeOptional(badgeText);

        if (string.Equals(BadgeText, badgeText))
            return Result.Idempotance;

        BadgeText = badgeText;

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

    public Result Reorder(int displayOrder)
    {
        if (DisplayOrder == displayOrder)
            return Result.Idempotance;

        DisplayOrder = displayOrder;

        MarkAsUpdated();

        return Result.Success;
    }

    public Result MoveToCategory(string offeringCategoryId)
    {
        if (string.Equals(OfferingCategoryId, offeringCategoryId))
            return Result.Idempotance;

        OfferingCategoryId = offeringCategoryId;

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

    public Result RecordOpened()
    {
        OpenedCount += 1;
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

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();

    private static List<string> NormalizeList(List<string>? items)
        => items?
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
}
