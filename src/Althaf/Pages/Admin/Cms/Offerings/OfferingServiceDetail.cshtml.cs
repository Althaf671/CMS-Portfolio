

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Cms.Offerings;

[Authorize(Policy = AppPermissions.OfferingCategories.ReadDetail)]
[EnableRateLimiting(RateLimitingPolicies.MediumRateResource)]
public class OfferingServiceDetailModel : OfferingCategoryPageModel
{
    [BindProperty]
    public EditOfferingServiceRequest EditRequest { get; set; } = new();

    public OfferingServiceDetailResponse Package { get; set; } = new();
    public IReadOnlyList<SelectListItem> ServiceOptions { get; set; } = [];

    public OfferingServiceDetailModel(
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

        EditRequest = new EditOfferingServiceRequest
        {
            OfferingCategoryId = Package.OfferingCategoryId,
            Name = Package.Name,
            ShortCode = Package.ShortCode,
            Slug = Package.Slug,
            Tagline = Package.Tagline,
            Description = Package.Description,
            Price = Package.Price?.Amount ?? 0,
            DurationInMinutes = Package.DurationInMinutes,
            MaxParticipant = Package.MaxParticipant,
            Inclusions = [.. Package.Inclusions],
            DeliveryEstimate = Package.DeliveryEstimate,
            RevisionLimit = Package.RevisionLimit,
            SupportDurationDays = Package.SupportDurationDays,
            TechStack = [.. Package.TechStack],
            Deliverables = Package.Deliverables,
            TermsAndConditions = Package.TermsAndConditions,
            ContactEmail = Package.ContactEmail,
            ContactPhoneNumber = Package.ContactPhoneNumber,
            IsFeatured = Package.IsFeatured,
            IsPopular = Package.IsPopular,
            BadgeText = Package.BadgeText,
            MetaTitle = Package.MetaTitle,
            MetaDescription = Package.MetaDescription,
            DisplayOrder = Package.DisplayOrder,
            IsActive = Package.IsActive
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

        var res = await _packageCommandService.EditAsync(id, EditRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(EditRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        if (res.IsIdempotent)
            TempData["ToastInfo"] = "Tidak ada perubahan baru pada paket.";
        else
            TempData["ToastSuccess"] = "Paket developer berhasil diperbarui.";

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

        var res = await _packageCommandService.DeleteAsync(id, cancellationToken);
        if (res.IsFailure)
        {
            _toast.ToastError("Gagal", res.Error.Description!);
            return Redirect($"/admin/dashboard/offerings/services/{Uri.EscapeDataString(id)}");
        }

        TempData["ToastSuccess"] = "Paket developer berhasil dihapus.";

        if (IsAjax)
            return new JsonResult(new { redirect = "/admin/dashboard/offerings" });

        return Redirect("/admin/dashboard/offerings");
    }

    private async Task LoadPackageInfoAsync(string id, CancellationToken cancellationToken)
    {
        var data = await _packageQueryService.GetByIdAsync(id, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        Package = data.Value!;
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

    private async Task LoadPageDataAsync(string id, CancellationToken cancellationToken)
    {
        await LoadPackageInfoAsync(id, cancellationToken);

        if (User.HasPermissions(AppPermissions.OfferingCategories.Edit))
            await LoadServiceOptionsAsync(cancellationToken);
    }
}
