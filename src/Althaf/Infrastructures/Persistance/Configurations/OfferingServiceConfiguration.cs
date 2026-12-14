

using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Althaf.Web.Infrastructures.Persistance.Configurations;

internal sealed class OfferingServiceConfiguration : IEntityTypeConfiguration<OfferingService>
{
    public void Configure(EntityTypeBuilder<OfferingService> builder)
    {
        builder.ToTable("offering_service");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.OfferingCategoryId)
            .HasFilter("\"is_deleted\" = false");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false");

        builder.Property(x => x.Id)
            .HasColumnName("offering_service_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.OfferingCategoryId)
            .HasColumnName("offering_category_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ShortCode)
            .HasColumnName("short_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(x => x.Tagline)
            .HasColumnName("tagline")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.DeliveryEstimate)
            .HasColumnName("delivery_estimate")
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.RevisionLimit)
            .HasColumnName("revision_limit")
            .IsRequired(false);

        builder.Property(x => x.SupportDurationDays)
            .HasColumnName("support_duration_days")
            .IsRequired(false);

        builder.Property(x => x.TechStack)
            .HasColumnName("tech_stack")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.Deliverables)
            .HasColumnName("deliverables")
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(x => x.TermsAndConditions)
            .HasColumnName("terms_and_conditions")
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(x => x.ContactEmail)
            .HasColumnName("contact_email")
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(x => x.ContactPhoneNumber)
            .HasColumnName("contact_phone_number")
            .HasMaxLength(30)
            .IsRequired(false);

        builder.Property(x => x.IsFeatured)
            .HasColumnName("is_featured")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.IsPopular)
            .HasColumnName("is_popular")
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(x => x.BadgeText)
            .HasColumnName("badge_text")
            .HasMaxLength(50)
            .IsRequired(false);

        builder.Property(x => x.MetaTitle)
            .HasColumnName("meta_title")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.MetaDescription)
            .HasColumnName("meta_description")
            .HasMaxLength(300)
            .IsRequired();

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("offering_service_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("offering_service_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.OwnsOne(x => x.Price, price =>
        {
            price.Property(p => p.Amount)
                .HasColumnName("offering_service_price_amount")
                .HasColumnType("numeric(18,2)")
                .IsRequired();

            price.Property(p => p.Currency)
                .HasColumnName("offering_service_price_currency")
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsRequired();
        });
        builder.Navigation(x => x.Price).IsRequired();

        builder.Property(x => x.DurationInMinutes)
            .HasColumnName("duration_in_minutes")
            .IsRequired(false);

        builder.Property(x => x.MaxParticipant)
            .HasColumnName("max_participant")
            .IsRequired(false);

        builder.Property(x => x.Inclusions)
            .HasColumnName("inclusions")
            .HasColumnType("text[]")
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(x => x.OpenedCount)
            .HasColumnName("opened_count")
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

        builder.HasOne<OfferingCategory>()
            .WithMany()
            .HasForeignKey(x => x.OfferingCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
