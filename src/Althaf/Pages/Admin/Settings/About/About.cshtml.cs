

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.Pages.Admin.Settings.About;

public class AboutModel : DashboardPageModel
{
    public AboutModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService)
        : base(userContext, notyfService, authorizationService)
    {
    }

    public IActionResult OnGet() => Page();
}
