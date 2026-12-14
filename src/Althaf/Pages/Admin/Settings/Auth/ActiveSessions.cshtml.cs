

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Settings.Auth;

[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class ActiveSessionsModel : DashboardPageModel
{
    public ActiveSessionsModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService)
        : base(userContext, notyfService, authorizationService)
    {
    }

    public IActionResult OnGet() => Page();
}
