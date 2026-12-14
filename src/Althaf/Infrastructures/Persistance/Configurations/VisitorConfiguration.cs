/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Visitors.Domain.Entities;
using Althaf.Web.SharedKernel.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Althaf.Web.Infrastructures.Persistance.Configurations;

/// <summary>
/// Entity ini hard-deletable
/// </summary>
internal sealed class VisitorConfiguration : IEntityTypeConfiguration<Visitor>
{
    public void Configure(EntityTypeBuilder<Visitor> builder)
    {
        builder.ToTable("visitor");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("visitor_id")
            .HasMaxLength(EntityConstant.UlidAbsoluteLength)
            .ValueGeneratedNever();

        builder.Property(x => x.FirstVisitedAt)
            .HasColumnName("first_visited_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(x => x.LastVisitedAt)
            .HasColumnName("last_visited_at")
            .HasColumnType("timestamptz")
            .IsRequired();
    }
}