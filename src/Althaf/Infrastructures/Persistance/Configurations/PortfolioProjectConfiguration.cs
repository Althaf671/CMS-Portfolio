/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Domain.Entities;
using Althaf.Web.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Althaf.Web.Infrastructures.Persistance.Configurations;

internal sealed class PortfolioProjectConfiguration : IEntityTypeConfiguration<PortfolioProject>
{
    public void Configure(EntityTypeBuilder<PortfolioProject> builder)
    {
        builder.ToTable("portfolio_project");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.PortfolioCategoryId)
            .HasFilter("\"is_deleted\" = false");

        builder.HasIndex(x => x.Slug)
            .IsUnique()
            .HasFilter("\"is_deleted\" = false"); ;

        builder.Property(x => x.Id)
            .HasColumnName("portfolio_project_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Slug)
            .HasColumnName("slug")
            .HasMaxLength(180)
            .IsRequired();

        builder.Property(x => x.Tagline)
            .HasColumnName("tagline")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ClientName)
            .HasColumnName("client_name")
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.Role)
            .HasColumnName("role")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.TechStack)
            .HasColumnName("tech_stack")
            .IsRequired();

        builder.Property(x => x.LiveOrRepoUrl)
            .HasColumnName("live_or_repo_url")
            .HasConversion(
                u => u == null ? null : u.ToString(),
                s => string.IsNullOrWhiteSpace(s) ? null : new Uri(s))
            .HasMaxLength(2056)
            .IsRequired(false);

        builder.Property(x => x.StartedAt)
            .HasColumnName("started_at")
            .IsRequired(false);

        builder.Property(x => x.CompletedAt)
            .HasColumnName("completed_at")
            .IsRequired(false);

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

        builder.Property(x => x.Description)
            .HasColumnName("description")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.CaseStudy)
            .HasColumnName("case_study")
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(x => x.KeyFeatures)
            .HasColumnName("key_features")
            .HasColumnType("text")
            .IsRequired(false);

        builder.Property(x => x.VideoDemoUrl)
            .HasColumnName("video_demo_url")
            .HasConversion(
                u => u == null ? null : u.ToString(),
                s => string.IsNullOrWhiteSpace(s) ? null : new Uri(s))
            .HasMaxLength(2056)
            .IsRequired(false);

        builder.OwnsOne(x => x.Image, image =>
        {
            image.Property(p => p.Url)
                .HasColumnName("portfolio_project_image_url")
                .HasConversion(u => u.ToString(), s => new Uri(s))
                .HasMaxLength(2056)
                .IsRequired();

            image.Property(p => p.PublicId)
                .HasColumnName("portfolio_project_image_public_id")
                .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
                .IsRequired();
        });
        builder.Navigation(x => x.Image).IsRequired();

        builder.Property(x => x.IsPublished)
            .HasColumnName("is_published")
            .IsRequired();

        builder.Property(x => x.DisplayOrder)
            .HasColumnName("display_order")
            .IsRequired();

        builder.Property(x => x.ViewCount)
            .HasColumnName("view_count")
            .IsRequired();

        builder.Property(x => x.PortfolioCategoryId)
            .HasColumnName("gallery_category_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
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

        builder.HasOne<PortfolioCategory>()
            .WithMany()
            .HasForeignKey(x => x.PortfolioCategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}