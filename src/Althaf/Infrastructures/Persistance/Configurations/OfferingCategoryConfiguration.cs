

using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Althaf.Web.Infrastructures.Persistance.Configurations;

internal sealed class OfferingCategoryConfiguration : IEntityTypeConfiguration<OfferingCategory>
{
    public void Configure(EntityTypeBuilder<OfferingCategory> builder)
    {
        builder.ToTable("offering_category");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.Property(x => x.Id)
            .HasColumnName("offering_category_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.ShortCode)
            .HasColumnName("short_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Tagline)
            .HasColumnName("tagline")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.IconName)
            .HasColumnName("icon_name")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.IsFeatured)
            .HasColumnName("is_featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.MetaTitle)
            .HasColumnName("meta_title")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.MetaDescription)
            .HasColumnName("meta_description")
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(x => x.StartingPrice)
            .HasColumnName("starting_price")
            .HasPrecision(18, 2)
            .IsRequired(false);

        builder.Property(x => x.DeliveryEstimate)
            .HasColumnName("delivery_estimate")
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.CtaLabel)
            .HasColumnName("cta_label")
            .HasMaxLength(60)
            .IsRequired(false);

        builder.Property(x => x.CtaUrl)
            .HasColumnName("cta_url")
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.BadgeText)
            .HasColumnName("badge_text")
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(x => x.TargetAudience)
            .HasColumnName("target_audience")
            .HasMaxLength(100)
            .IsRequired(false);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("offering_category_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("offering_category_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.Property(x => x.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.RequiresSchedule)
            .HasColumnName("requires_schedule")
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired(false);

        builder.Property(x => x.IsDeleted)
            .HasColumnName("is_deleted")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.DeletedAt)
            .HasColumnName("deleted_at")
            .HasColumnType("timestamptz")
            .IsRequired(false);

        builder.Property(x => x.RowVersion)
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Ignore(x => x.DomainEvents);
    }
}
