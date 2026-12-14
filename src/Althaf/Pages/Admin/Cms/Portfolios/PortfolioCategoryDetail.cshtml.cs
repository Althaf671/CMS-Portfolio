

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Cms.Portfolios;

[Authorize(Policy = AppPermissions.Portfolios.ReadDetail)]
[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class PortfolioCategoryDetailModel : PortfolioPageModel
{
    [BindProperty]
    public EditPortfolioCategoryRequest EditRequest { get; set; } = new();

    public PortfolioCategoryDetailResponse Category { get; set; } = new();
    public PortfolioProjectLookupListResponse CategoryItems { get; set; } = new();

    public PortfolioCategoryDetailModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IPortfolioCategoryQueryService categoryQueryService,
        IPortfolioCategoryCommandService categoryCommandService,
        IPortfolioProjectQueryService itemQueryService,
        IPortfolioProjectCommandService itemCommandService)
        : base(
            userContext,
            notyfService,
            authorizationService,
            categoryQueryService,
            categoryCommandService,
            itemQueryService,
            itemCommandService)
    {
    }

    public async Task<IActionResult> OnGetAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (TempData["ToastSuccess"] is string message)
            _toast.ToastSuccess("Sukses", message);

        await LoadPageDataAsync(id, cancellationToken);

        EditRequest = new EditPortfolioCategoryRequest
        {
            Name = Category.Name,
            ShortCode = Category.ShortCode,
            Slug = Category.Slug,
            DisplayOrder = Category.DisplayOrder,
            IsFeatured = Category.IsFeatured,
            MetaTitle = Category.MetaTitle,
            MetaDescription = Category.MetaDescription,
            TagLine = Category.TagLine,
            IconName = Category.IconName,
            BadgeText = Category.BadgeText,
            Description = Category.Description,
            IsActive = Category.IsActive,
            RelatedOfferingCategoryId = Category.RelatedOfferingCategoryId
        };

        return Page();
    }

    public async Task<IActionResult> OnPostEditAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.Portfolios.Edit))
            return Forbid();

        KeepOnly(nameof(EditRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        var res = await _categoryCommandService.EditAsync(id, EditRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(EditRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Kategori portfolio berhasil diperbarui.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.Portfolios.Delete))
            return Forbid();

        var res = await _categoryCommandService.DeleteAsync(id, cancellationToken);
        if (res.IsFailure)
        {
            _toast.ToastError("Gagal", res.Error.Description!);
            return Redirect($"/admin/dashboard/blog-portfolios/categories/{Uri.EscapeDataString(id)}");
        }

        TempData["ToastSuccess"] = "Kategori portfolio berhasil dihapus.";

        if (IsAjax)
            return new JsonResult(new { redirect = "/admin/dashboard/blog-portfolios" });

        return Redirect("/admin/dashboard/blog-portfolios");
    }

    private async Task LoadCategoryInfoAsync(string id, CancellationToken cancellationToken)
    {
        var data = await _categoryQueryService.GetByIdAsync(id, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        Category = data.Value!;
    }

    private async Task LoadCategoryItemsAsync(string id, CancellationToken cancellationToken)
    {
        var data = await _itemQueryService.GetLookupListByCategoryIdAsync(id, 1, 100, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        CategoryItems = data.Value!;
    }

    private async Task LoadPageDataAsync(string id, CancellationToken cancellationToken)
    {
        await LoadCategoryInfoAsync(id, cancellationToken);
        await LoadCategoryItemsAsync(id, cancellationToken);
    }
}
