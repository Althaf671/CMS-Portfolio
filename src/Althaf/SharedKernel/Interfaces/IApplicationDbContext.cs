/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Infrastructures.Auditing;
using Althaf.Web.Infrastructures.Outbox;
using Althaf.Web.Infrastructures.Storage;
using Althaf.Web.Modules.Notifications.Domain.Entities;
using Althaf.Web.Modules.Portfolios.Domain.Entities;
using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.Modules.Visitors.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Althaf.Web.SharedKernel.Interfaces;

public interface IApplicationDbContext
{
    internal DbSet<ApplicationUser> ApplicationUsers { get; }
    internal DbSet<IdentityUserRole<string>> UserRoles { get; }
    internal DbSet<IdentityRole> Roles { get; }
    internal DbSet<OutboxMessage> OutboxMessages { get; }
    internal DbSet<AuditLog> AuditLogs { get; }
    internal DbSet<Notification> Notifications { get; }
    internal DbSet<PendingFileDeletion> PendingFileDeletions { get; }

    internal DbSet<PortfolioCategory> PortfolioCategories { get; }
    internal DbSet<PortfolioProject> PortfolioProjects { get; }
    internal DbSet<OfferingCategory> OfferingCategories { get; }
    internal DbSet<OfferingService> OfferingServices { get; }

    internal DbSet<Visitor> Visitors { get; }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);

    public Task<IDbContextTransaction> BeginTransactionAsync(
        CancellationToken ct);
}