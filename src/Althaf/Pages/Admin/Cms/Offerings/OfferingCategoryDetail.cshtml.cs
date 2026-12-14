

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Cms.Offerings;

[Authorize(Policy = AppPermissions.OfferingCategories.ReadDetail)]
[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class OfferingCategoryDetailModel : OfferingCategoryPageModel
{
    [BindProperty]
    public EditOfferingCategoryRequest EditRequest { get; set; } = new();

    public OfferingCategoryDetailResponse Service { get; set; } = new();
    public OfferingServiceLookupListResponse ServicePackages { get; set; } = new();

    public OfferingCategoryDetailModel(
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

    public async Task<IActionResult> OnGetAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (TempData["ToastSuccess"] is string message)
            _toast.ToastSuccess("Sukses", message);

        if (TempData["ToastInfo"] is string infoMessage)
            _toast.ToastInfo("Info", infoMessage);

        await LoadPageDataAsync(id, cancellationToken);

        EditRequest = new EditOfferingCategoryRequest
        {
            Name = Service.Name,
            ShortCode = Service.ShortCode,
            Slug = Service.Slug,
            Tagline = Service.Tagline,
            IconName = Service.IconName,
            IsFeatured = Service.IsFeatured,
            MetaTitle = Service.MetaTitle,
            MetaDescription = Service.MetaDescription,
            StartingPrice = Service.StartingPrice,
            DeliveryEstimate = Service.DeliveryEstimate,
            CtaLabel = Service.CtaLabel,
            CtaUrl = Service.CtaUrl,
            BadgeText = Service.BadgeText,
            TargetAudience = Service.TargetAudience,
            Description = Service.Description,
            Type = Service.Type,
            RequiresSchedule = Service.RequiresSchedule,
            DisplayOrder = Service.DisplayOrder,
            IsActive = Service.IsActive
        };

        return Page();
    }

    public async Task<IActionResult> OnPostEditAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.OfferingCategories.Edit))
            return Forbid();

        KeepOnly(nameof(EditRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        var res = await _serviceCommandService.EditAsync(id, EditRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(EditRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        if (res.IsIdempotent)
            TempData["ToastInfo"] = "Tidak ada perubahan baru pada jasa.";
        else
            TempData["ToastSuccess"] = "Jasa developer berhasil diperbarui.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.OfferingCategories.Delete))
            return Forbid();

        var res = await _serviceCommandService.DeleteAsync(id, cancellationToken);
        if (res.IsFailure)
        {
            _toast.ToastError("Gagal", res.Error.Description!);
            return Redirect($"/admin/dashboard/offerings/categories/{Uri.EscapeDataString(id)}");
        }

        TempData["ToastSuccess"] = "Jasa developer berhasil dihapus.";

        if (IsAjax)
            return new JsonResult(new { redirect = "/admin/dashboard/offerings" });

        return Redirect("/admin/dashboard/offerings");
    }

    private async Task LoadServiceInfoAsync(string id, CancellationToken cancellationToken)
    {
        var data = await _serviceQueryService.GetByIdAsync(id, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        Service = data.Value!;
    }

    private async Task LoadServicePackagesAsync(string id, CancellationToken cancellationToken)
    {
        var data = await _packageQueryService.GetLookupListByServiceIdAsync(id, 1, 100, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        ServicePackages = data.Value!;
    }

    private async Task LoadPageDataAsync(string id, CancellationToken cancellationToken)
    {
        await LoadServiceInfoAsync(id, cancellationToken);
        await LoadServicePackagesAsync(id, cancellationToken);
    }
}
