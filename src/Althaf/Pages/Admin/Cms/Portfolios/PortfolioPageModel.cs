

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Althaf.Web.Pages.Admin.Cms.Portfolios;

public abstract class PortfolioPageModel : DashboardPageModel
{
    protected readonly IPortfolioCategoryQueryService _categoryQueryService;
    protected readonly IPortfolioCategoryCommandService _categoryCommandService;
    protected readonly IPortfolioProjectQueryService _itemQueryService;
    protected readonly IPortfolioProjectCommandService _itemCommandService;

    protected PortfolioPageModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IPortfolioCategoryQueryService categoryQueryService,
        IPortfolioCategoryCommandService categoryCommandService,
        IPortfolioProjectQueryService itemQueryService,
        IPortfolioProjectCommandService itemCommandService)
        : base(userContext, notyfService, authorizationService)
    {
        _categoryQueryService = categoryQueryService;
        _categoryCommandService = categoryCommandService;
        _itemQueryService = itemQueryService;
        _itemCommandService = itemCommandService;
    }
}
