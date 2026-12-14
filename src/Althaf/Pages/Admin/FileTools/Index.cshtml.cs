using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Interfaces;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.FileTools;

[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class IndexModel : DashboardPageModel
{
    public IndexModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService)
        : base(userContext, notyfService, authorizationService)
    {
    }

    public IActionResult OnGet() => Page();
}
