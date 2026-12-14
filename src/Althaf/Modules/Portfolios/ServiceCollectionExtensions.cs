/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Services;
using Althaf.Web.Modules.Portfolios.Interfaces;

namespace Althaf.Web.Modules.Portfolios;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPortfoliosModule(
        this IServiceCollection services)
    {
        services.AddScoped<IPortfolioCategoryCommandService, PortfolioCategoryCommandService>();
        services.AddScoped<IPortfolioCategoryQueryService, PortfolioCategoryQueryService>();

        services.AddScoped<IPortfolioProjectCommandService, PortfolioProjectCommandService>();
        services.AddScoped<IPortfolioProjectQueryService, PortfolioProjectQueryService>();

        return services;
    }
}