/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using Althaf.Web.SharedKernel.Interfaces;

namespace Althaf.Web.Infrastructures.Auditing;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAuditingInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<IAuditLogger, AuditLogger>();
        services.AddScoped<AuditSaveChangesInterceptor>();

        return services;
    }
}