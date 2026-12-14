

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Althaf.Web.Pages.Admin.Cms.Offerings;

public abstract class OfferingCategoryPageModel : DashboardPageModel
{
    protected readonly IOfferingCategoryQueryService _serviceQueryService;
    protected readonly IOfferingCategoryCommandService _serviceCommandService;
    protected readonly IOfferingServiceQueryService _packageQueryService;
    protected readonly IOfferingServiceCommandService _packageCommandService;

    protected OfferingCategoryPageModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IOfferingCategoryQueryService serviceQueryService,
        IOfferingCategoryCommandService serviceCommandService,
        IOfferingServiceQueryService packageQueryService,
        IOfferingServiceCommandService packageCommandService)
        : base(userContext, notyfService, authorizationService)
    {
        _serviceQueryService = serviceQueryService;
        _serviceCommandService = serviceCommandService;
        _packageQueryService = packageQueryService;
        _packageCommandService = packageCommandService;
    }
}
