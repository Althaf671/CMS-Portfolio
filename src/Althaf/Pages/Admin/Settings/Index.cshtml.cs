

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Settings;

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
