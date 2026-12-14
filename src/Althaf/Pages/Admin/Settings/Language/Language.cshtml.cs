using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.Pages.Admin.Settings.Language;

public class LanguageModel : DashboardPageModel
{
    public LanguageModel(IUserContext u, INotyfService n, IAuthorizationService a) : base(u, n, a) { }
    public IActionResult OnGet() => Page();
}
