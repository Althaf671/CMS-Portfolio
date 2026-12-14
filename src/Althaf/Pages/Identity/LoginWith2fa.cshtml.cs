/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Identity;

[AllowAnonymous]
[EnableRateLimiting(RateLimitingPolicies.HighRateAuth)]
public class LoginWith2faModel : PageModel
{
    private readonly IIdentityService _identityService;
    private readonly INotyfService _toast;

    public LoginWith2faModel(
        IIdentityService identityService,
        INotyfService toast)
    {
        _identityService = identityService;
        _toast = toast;
    }

    public sealed class InputModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Kode autentikator wajib diisi.")]
        public string Code { get; set; } = string.Empty;
        public bool RememberMachine { get; set; }
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }
    public bool RememberMe { get; set; }

    public IActionResult OnGet(bool rememberMe = false, string? returnUrl = null)
    {
        RememberMe = rememberMe;
        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(bool rememberMe = false, string? returnUrl = null)
    {
        RememberMe = rememberMe;
        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;

        if (!ModelState.IsValid)
        {
            _toast.ToastError("Gagal Verifikasi", "Periksa kembali kode autentikator Anda.");
            return Page();
        }

        var result = await _identityService.LoginWith2faAsync(
            new LoginWith2faRequest(Input.Code, rememberMe, Input.RememberMachine));

        if (result.IsFailure)
        {
            _toast.ToastError("Gagal Verifikasi", result.Error.Description!);
            ModelState.AddModelError(string.Empty, result.Error.Description!);
            return Page();
        }

        _toast.ToastInfo("Berhasil Masuk", result.Value!);

        if (!string.IsNullOrWhiteSpace(ReturnUrl))
            return LocalRedirect(ReturnUrl);

        return LocalRedirect(HttpContext.User.IsAdmin() ? "/admin/dashboard" : "/");
    }
}
