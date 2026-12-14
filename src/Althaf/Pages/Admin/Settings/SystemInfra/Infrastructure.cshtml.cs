// Barcelle
// Copyright (c) 2026
// Modification, redistribution, and commercial use are prohibited.

using Althaf.Web.Infrastructures.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Althaf.Web.Pages.Admin.Settings.SystemInfra;

[Authorize(Roles = AppRoles.SuperAdmin)]
public class InfrastructureModel : PageModel
{
    public void OnGet() { }
}
