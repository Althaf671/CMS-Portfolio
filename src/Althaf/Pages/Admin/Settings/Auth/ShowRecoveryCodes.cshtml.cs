

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.Pages.Admin.Settings.Auth;

public class ShowRecoveryCodesModel : DashboardPageModel
{
    [TempData]
    public string[]? RecoveryCodes { get; set; }

    public ShowRecoveryCodesModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService)
        : base(userContext, notyfService, authorizationService)
    {
    }

    public IActionResult OnGet()
    {
        if (RecoveryCodes is null || RecoveryCodes.Length == 0)
            return RedirectToPage("./TwoFactorAuthentication");

        return Page();
    }
}
