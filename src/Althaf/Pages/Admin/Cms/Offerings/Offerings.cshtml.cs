

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Cms.Offerings;

[Authorize(Policy = AppPermissions.OfferingCategories.ReadOverview)]
[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class OfferingsModel : OfferingCategoryPageModel
{
    [BindProperty]
    public CreateOfferingCategoryRequest CreateServiceRequest { get; set; } = new();

    [BindProperty]
    public CreateOfferingServiceRequest CreatePackageRequest { get; set; } = new();

    public IReadOnlyList<SelectListItem> ServiceOptions { get; set; } = [];
    public OfferingCategoryLookupListResponse Services { get; set; } = new();
    public OfferingServiceLookupListResponse Packages { get; set; } = new();
    public IReadOnlyList<MetricViewModel> MetricItems { get; set; } = [];

    public OfferingsModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IOfferingCategoryQueryService serviceQueryService,
        IOfferingCategoryCommandService serviceCommandService,
        IOfferingServiceQueryService packageQueryService,
        IOfferingServiceCommandService packageCommandService)
        : base(
            userContext,
            notyfService,
            authorizationService,
            serviceQueryService,
            serviceCommandService,
            packageQueryService,
            packageCommandService)
    {
    }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken = default)
    {
        if (TempData["ToastSuccess"] is string message)
            _toast.ToastSuccess("Sukses", message);

        await LoadPageDataAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostCreateServiceAsync(
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.OfferingCategories.Create))
            return Forbid();

        KeepOnly(nameof(CreateServiceRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var res = await _serviceCommandService.CreateAsync(CreateServiceRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(CreateServiceRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Jasa developer berhasil dibuat.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreatePackageAsync(
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.OfferingCategories.Create))
            return Forbid();

        KeepOnly(nameof(CreatePackageRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var res = await _packageCommandService.CreateAsync(CreatePackageRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(CreatePackageRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Paket developer berhasil dibuat.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    private async Task LoadDataTablesAsync(CancellationToken cancellationToken)
    {
        var services = await _serviceQueryService.GetLookupListAsync(1, 100, cancellationToken);
        if (services.IsFailure)
        {
            _toast.ToastError("Gagal", services.Error.Description!);
            return;
        }

        var packages = await _packageQueryService.GetLookupListAsync(1, 100, cancellationToken);
        if (packages.IsFailure)
        {
            _toast.ToastError("Gagal", packages.Error.Description!);
            return;
        }

        Services = services.Value!;
        Packages = packages.Value!;

        if (User.HasPermissions(AppPermissions.OfferingCategories.Create))
            await LoadServiceOptionsAsync(cancellationToken);
    }

    private async Task LoadServiceOptionsAsync(
        CancellationToken cancellationToken)
    {
        var options = await _serviceQueryService.GetOptionAsync(cancellationToken);
        if (options.IsFailure)
        {
            _toast.ToastError("Gagal", options.Error.Description!);
            return;
        }

        ServiceOptions = options.Value!
            .Select(x => new SelectListItem { Value = x.Id, Text = x.Name })
            .ToList();
    }

    private async Task LoadMetricDataAsync(CancellationToken cancellationToken)
    {
        var data = await _serviceQueryService.GetMetricAsync(cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", $"Gagal memuat metric: {data.Error.Description}");
        }

        var metrics = data.Value!;

        var serviceSubtitle = metrics.TotalServiceCount == 0
            ? "Belum ada jasa terdaftar"
            : metrics.ServicesWithoutActivePackageCount > 0
                ? $"{metrics.ServicesWithoutActivePackageCount} jasa belum punya paket aktif"
                : "Semua jasa sudah punya paket";

        var activePackageSubtitle = metrics.ActivePackageCount == 0
            ? "Belum ada paket yang tayang"
            : $"{metrics.ActiveScheduledPackageCount} pakai booking · {metrics.ActiveUnscheduledPackageCount} langsung pesan";

        var inactivePackageSubtitle = metrics.InactivePackageCount != 0
            ? $"Terdapat {metrics.InactivePackageCount} booking berjalan"
            : "Belum ada booking masuk";

        var inquirySubtitle = metrics.TotalPackageInquiryCount == 0
            ? "Belum ada paket dipesan"
            : !string.IsNullOrWhiteSpace(metrics.TopPackageName)
                ? $"Terlaris: {metrics.TopPackageName}"
                : "Total pesanan paket";

        MetricItems =
        [
            new()
            {
                Title = "Jasa developer",
                Subtitle = serviceSubtitle,
                Icon = "briefcase",
                Value = metrics.TotalServiceCount.ToString(),
                Accent = metrics.ServicesWithoutActivePackageCount > 0
                    ? "warning"
                    : metrics.TotalServiceCount > 0 ? "success" : null,
                ShowDetailAction = true
            },
            new()
            {
                Title = "Jasa Aktif",
                Subtitle = activePackageSubtitle,
                Icon = "check-circle",
                Value = metrics.ActivePackageCount.ToString(),
                Accent = metrics.ActivePackageCount == 0 ? "warning" : "info",
                ShowDetailAction = true
            },
            new()
            {
                Title = "Booking Berjalan",
                Subtitle = inactivePackageSubtitle,
                Icon = "calendar-check",
                Value = metrics.InactivePackageCount.ToString(),
                ShowDetailAction = true
            },
            new()
            {
                Title = "Total Pemesan",
                Subtitle = inquirySubtitle,
                Icon = "users-three",
                Value = metrics.TotalPackageInquiryCount.ToString(),
                Accent = metrics.TotalPackageInquiryCount > 0 ? "success" : null,
                ShowDetailAction = true
            }
        ];
    }

    private async Task LoadPageDataAsync(CancellationToken cancellationToken)
    {
        await LoadMetricDataAsync(cancellationToken);
        await LoadDataTablesAsync(cancellationToken);
    }
}
