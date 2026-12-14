

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Settings.Auth;

[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class IndexModel : DashboardPageModel
{
    private readonly IIdentityService _identityService;

    public TwoFactorStatusResponse TwoFactorStatus { get; set; } = new(false, false, 0);

    public IndexModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IIdentityService identityService)
        : base(userContext, notyfService, authorizationService)
    {
        _identityService = identityService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var status = await _identityService.GetTwoFactorStatusAsync();
        if (status.IsSuccess)
            TwoFactorStatus = status.Value!;

        return Page();
    }
}
