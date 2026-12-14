

using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Views;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;
using OpenTelemetry.Metrics;

namespace Althaf.Web.Pages.Admin.Cms.Portfolios;

[Authorize(Policy = AppPermissions.Portfolios.ReadOverview)]
[EnableRateLimiting(RateLimitingPolicies.LowRateResource)]
public class PortfoliosModel : PortfolioPageModel
{
    [BindProperty]
    public CreatePortfolioCategoryRequest CreateCategoryRequest { get; set; } = new();

    [BindProperty]
    public CreatePortfolioProjectRequest CreateItemRequest { get; set; } = new();

    public IReadOnlyList<SelectListItem> CategoryOptions { get; set; } = [];
    public PortfolioCategoryLookupListResponse Categories { get; set; } = new();
    public PortfolioProjectLookupListResponse Items { get; set; } = new();
    public IReadOnlyList<MetricViewModel> MetricItems { get; set; } = [];

    public PortfoliosModel(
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
        CancellationToken cancellationToken = default)
    {
        if (TempData["ToastSuccess"] is string message)
            _toast.ToastSuccess("Sukses", message);

        await LoadPageDataAsync(cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnGetItemsAsync(
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var res = await _itemQueryService.GetLookupListAsync(page, pageSize, cancellationToken);
        if (res.IsFailure)
            return new JsonResult(new PortfolioProjectLookupListResponse());

        return new JsonResult(res.Value);
    }

    public async Task<IActionResult> OnGetCategoriesAsync(
        int page = 1,
        int pageSize = 12,
        CancellationToken cancellationToken = default)
    {
        var res = await _categoryQueryService.GetLookupListAsync(page, pageSize, cancellationToken);
        if (res.IsFailure)
            return new JsonResult(new PortfolioCategoryLookupListResponse());

        return new JsonResult(res.Value);
    }

    public async Task<IActionResult> OnPostCreateCategoryAsync(
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.Portfolios.Create))
            return Forbid();

        KeepOnly(nameof(CreateCategoryRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var res = await _categoryCommandService.CreateAsync(
            CreateCategoryRequest,
            cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(CreateCategoryRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Kategori portfolio berhasil dibuat.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCreateItemAsync(
        CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(AppPermissions.Portfolios.Create))
            return Forbid();

        KeepOnly(nameof(CreateItemRequest));
        if (!ModelState.IsValid)
        {
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        var res = await _itemCommandService.CreateAsync(CreateItemRequest, cancellationToken);
        if (res.IsFailure)
        {
            AddModelErrors(res.Errors, nameof(CreateItemRequest));
            if (IsAjax) return AjaxErrors();
            await LoadPageDataAsync(cancellationToken);
            return Page();
        }

        TempData["ToastSuccess"] = "Projek portfolio berhasil dibuat.";

        if (IsAjax)
            return new JsonResult(new { redirect = Request.Path.Value });

        return RedirectToPage();
    }

    private async Task LoadDataGridAsync(CancellationToken cancellationToken)
    {
        var categories = await _categoryQueryService.GetLookupListAsync(1, 12, cancellationToken);
        if (categories.IsFailure)
        {
            _toast.ToastError("Gagal", categories.Error.Description!);
            return;
        }

        var items = await _itemQueryService.GetLookupListAsync(1, 12, cancellationToken);
        if (items.IsFailure)
        {
            _toast.ToastError("Gagal", items.Error.Description!);
            return;
        }

        Categories = categories.Value!;
        Items = items.Value!;

        if (User.HasPermissions(AppPermissions.Portfolios.Create))
        {
            var allCategories = await _categoryQueryService.GetLookupListAsync(1, 100, cancellationToken);
            if (allCategories.IsSuccess)
            {
                CategoryOptions = allCategories.Value!.Items
                    .Where(c => c.IsActive)
                    .Select(c => new SelectListItem { Value = c.Id, Text = c.Name })
                    .ToList();
            }
        }
    }

    private async Task LoadMetricDataAsync(CancellationToken cancellationToken)
    {
        var data = await _categoryQueryService.GetMetricAsync(cancellationToken);
        if (data.IsFailure)
        {
            _toast.ToastError("Gagal", $"Gagal memuat metric: {data.Error.Description}");
        }

        var metrics = data.Value!;

        var totalSubtitle = metrics.TotalItemCount == 0
            ? "Belum ada projek  diunggah"
            : metrics.ItemsThisMonthCount > 0
                ? $"{metrics.ItemsThisMonthCount} ditambah bulan ini"
                : "Tersimpan di galeri";

        var publishedSubtitle = metrics.PublishedItemCount == 0
            ? "Belum ada projek  yang tayang"
            : "Tampil di etalase website";

        var draftSubtitle = (metrics.TotalItemCount, metrics.DraftItemCount) switch
        {
            (0, _) => "Belum ada projek dibuat",
            (_, 0) => "Semua projek sudah tayang",
            _ => "Belum tampil, siap ditinjau"
        };

        var categorySubtitle = metrics.ActiveCategoryCount == 0
            ? "Belum ada kategori aktif"
            : metrics.EmptyActiveCategoryCount > 0
                ? $"{metrics.EmptyActiveCategoryCount} kategori Belum ada projek "
                : "Semua kategori punya projek";

        MetricItems =
        [
            new()
            {
                Title = "Total Projek",
                Subtitle = totalSubtitle,
                Icon = "kanban",
                Value = metrics.TotalItemCount.ToString(),
                ShowDetailAction = true
            },
            new()
            {
                Title = "Tayang di Situs",
                Subtitle = publishedSubtitle,
                Icon = "eye",
                Value = metrics.PublishedItemCount.ToString(),
                Accent = metrics.PublishedItemCount == 0 ? "warning" : "success",
                ShowDetailAction = true
            },
            new()
            {
                Title = "Masih Draft",
                Subtitle = draftSubtitle,
                Icon = "eye-slash",
                Value = metrics.DraftItemCount.ToString(),
                Accent = metrics.DraftItemCount > 0 ? "info" : null,
                ShowDetailAction = true
            },
            new()
            {
                Title = "Kategori Aktif",
                Subtitle = categorySubtitle,
                Icon = "tag",
                Value = metrics.ActiveCategoryCount.ToString(),
                Accent = metrics.ActiveCategoryCount == 0 || metrics.EmptyActiveCategoryCount > 0
                    ? "warning"
                    : "success",
                ShowDetailAction = true
            }
        ];
    }

    private async Task LoadPageDataAsync(CancellationToken cancellationToken)
    {
        await LoadMetricDataAsync(cancellationToken);
        await LoadDataGridAsync(cancellationToken);
    }
}
