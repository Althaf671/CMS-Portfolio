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
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.Identity.Options;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Errors;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Identity;

public sealed record DevAdminOption(string Role, string Email, string Password);

[AllowAnonymous]
[EnableRateLimiting(RateLimitingPolicies.HighRateAuth)]
public class LoginModel : PageModel
{
    private readonly IIdentityService _identityService;
    private readonly INotyfService _toast;
    private readonly IWebHostEnvironment _environment;
    private readonly IConfiguration _configuration;

    public LoginModel(
        IIdentityService identityService,
        INotyfService toast,
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        _identityService = identityService;
        _toast = toast;
        _environment = environment;
        _configuration = configuration;
    }

    [BindProperty]
    public LoginRequest Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IReadOnlyList<DevAdminOption> DevAdminAccounts { get; private set; } = [];

    public IActionResult OnGet(
        string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return LocalRedirect(SafeReturnUrl(returnUrl));

        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;

        LoadDevAdminAccounts();
        return Page();
    }

    public async Task<IActionResult> OnPostLoginAsync(
        string? returnUrl = null)
    {
        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;

        if (!ModelState.IsValid)
        {
            LoadDevAdminAccounts();
            _toast.ToastError("Gagal Masuk", "Periksa kembali email dan kata sandi Anda.");
            return Page();
        }

        var result = await _identityService.LoginAsync(new LoginRequest
        {
            Email = Input.Email.Trim(),
            Password = Input.Password
        });

        if (result.IsFailure)
        {
            if (result.Error == AuthenticationErrors.RequiresTwoFactor)
            {
                return RedirectToPage("./LoginWith2fa", new
                {
                    ReturnUrl,
                    RememberMe = false
                });
            }

            LoadDevAdminAccounts();
            _toast.ToastError("Gagal Masuk", result.Error.Description!);
            return Page();
        }

        _toast.ToastInfo("Berhasil Masuk", result.Value!);

        if (!string.IsNullOrWhiteSpace(ReturnUrl))
            return LocalRedirect(ReturnUrl);

        return RedirectToPage();
    }

    private void LoadDevAdminAccounts()
    {
        if (!_environment.IsDevelopment())
            return;

        var credentials = _configuration
            .GetSection(AdminCredentialsOptions.SectionName)
            .Get<AdminCredentialsOptions>();

        if (credentials is null)
            return;

        DevAdminAccounts = credentials.ByRole
            .Where(kv => kv.Key != AppRoles.SuperAdmin)
            .Select(kv => new DevAdminOption(kv.Key, kv.Value.Email, kv.Value.Password))
            .ToList();
    }

    private string SafeReturnUrl(string? returnUrl) =>
        !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : GetDefaultRedirectByRole();

    private string GetDefaultRedirectByRole()
    {
        if (HttpContext.User.IsAdmin())
            return "/admin/dashboard";

        return "/";
    }
}