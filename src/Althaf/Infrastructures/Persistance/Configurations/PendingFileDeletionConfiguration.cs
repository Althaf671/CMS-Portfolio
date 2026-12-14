/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Infrastructures.Storage;
using Althaf.Web.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Althaf.Web.Infrastructures.Persistance.Configurations;

internal sealed class PendingFileDeletionConfiguration : IEntityTypeConfiguration<PendingFileDeletion>
{
    public void Configure(EntityTypeBuilder<PendingFileDeletion> builder)
    {
        builder.ToTable("pending_file_deletion");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ScheduledDeleteAt);
        builder.HasIndex(x => x.PublicId);

        builder.Property(x => x.Id)
            .HasColumnName("pending_file_deletion_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.PublicId)
            .HasColumnName("public_id")
            .HasMaxLength(FileMetadataConstant.MaxPublicIdLength)
            .IsRequired();

        builder.Property(x => x.MarkedAt)
            .HasColumnName("marked_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.ScheduledDeleteAt)
            .HasColumnName("scheduled_delete_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.RetryCount)
            .HasColumnName("retry_count")
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.LastError)
            .HasColumnName("last_error")
            .HasMaxLength(500)
            .IsRequired(false);
    }
}
