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
using Althaf.Web.Infrastructures.Persistance.Exceptions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Infrastructures.Persistance;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistance(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new ArgumentException("Database connection not found.");

        services.AddDbContext<IApplicationDbContext, ApplicationDbContext>((sp, options) =>
            options
                .UseNpgsql(connectionString)
                .AddInterceptors(new PostgresExceptionTranslatorInterceptor())
                .AddInterceptors(new OutboxSaveChangesInterceptor())
                .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>()));

        return services;
    }
}