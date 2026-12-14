

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Admin.Cms.Portfolios;

[Authorize(Policy = AppPermissions.Portfolios.ReadDetail)]
[EnableRateLimiting(RateLimitingPolicies.MediumRateResource)]
public class PortfolioProjectDetailModel : PortfolioPageModel
{
    [BindProperty]
    public EditPortfolioProjectRequest EditRequest { get; set; } = new();

    public PortfolioProjectDetailResponse Item { get; set; } = new();
    public IReadOnlyList<SelectListItem> CategoryOptions { get; set; } = [];

    public PortfolioProjectDetailModel(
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

        EditRequest = new EditPortfolioProjectRequest
        {
            Title = Item.Title,
            Slug = Item.Slug,
            Tagline = Item.Tagline,
            ClientName = Item.ClientName,
            Role = Item.Role,
            TechStack = [.. Item.TechStack],
            LiveOrRepoUrl = Item.LiveOrRepoUrl?.ToString(),
            VideoDemoUrl = Item.VideoDemoUrl?.ToString(),
            StartedAt = Item.StartedAt,
            CompletedAt = Item.CompletedAt,
            Status = Item.Status,
            IsFeatured = Item.IsFeatured,
            MetaTitle = Item.MetaTitle,
            MetaDescription = Item.MetaDescription,
            Description = Item.Description,
            CaseStudy = Item.CaseStudy,
            KeyFeatures = Item.KeyFeatures,
            IsPublished = Item.IsPublished,
            DisplayOrder = Item.DisplayOrder,
            PortfolioCategoryId = Item.PortfolioCategoryId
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

        var res = await _itemCommandService.EditAsync(id, EditRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(EditRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(id, cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Projek portfolio berhasil diperbarui.";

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

        var res = await _itemCommandService.DeleteAsync(id, cancellationToken);
        if (res.IsFailure)
        {
            _toast.ToastError("Gagal", res.Error.Description!);
            return Redirect($"/admin/dashboard/blog-portfolios/items/{Uri.EscapeDataString(id)}");
        }

        TempData["ToastSuccess"] = "Projek portfolio berhasil dihapus.";

        if (IsAjax)
            return new JsonResult(new { redirect = "/admin/dashboard/blog-portfolios" });

        return Redirect("/admin/dashboard/blog-portfolios");
    }

    private async Task LoadItemInfoAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var data = await _itemQueryService.GetByIdAsync(id, cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", data.Error.Description!);
            return;
        }

        Item = data.Value!;
    }

    private async Task LoadCategoryOptionsAsync(
        CancellationToken cancellationToken)
    {
        var options = await _categoryQueryService.GetOptionAsync(cancellationToken);
        if (options.IsFailure)
        {
            _toast.ToastError("Gagal", options.Error.Description!);
            return;
        }

        CategoryOptions = options.Value!
            .Select(x => new SelectListItem { Value = x.Id, Text = x.Name })
            .ToList();
    }

    private async Task LoadPageDataAsync(
        string id,
        CancellationToken cancellationToken)
    {
        await LoadItemInfoAsync(id, cancellationToken);

        if (User.HasPermissions(AppPermissions.Portfolios.Edit))
            await LoadCategoryOptionsAsync(cancellationToken);
    }
}
