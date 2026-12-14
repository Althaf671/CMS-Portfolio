using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.Pages.Admin.Settings.AuditLog;

public class AuditLogModel : DashboardPageModel
{
    public AuditLogModel(IUserContext u, INotyfService n, IAuthorizationService a) : base(u, n, a) { }
    public IActionResult OnGet() => Page();
}
