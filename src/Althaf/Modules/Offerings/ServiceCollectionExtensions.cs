

using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Services;

namespace Althaf.Web.Modules.Offerings;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddOfferingsModule(
        this IServiceCollection services)
    {
        services.AddScoped<IOfferingCategoryCommandService, OfferingCategoryCommandService>();
        services.AddScoped<IOfferingCategoryQueryService, OfferingCategoryQueryService>();

        services.AddScoped<IOfferingServiceCommandService, OfferingServiceCommandService>();
        services.AddScoped<IOfferingServiceQueryService, OfferingServiceQueryService>();

        return services;
    }
}