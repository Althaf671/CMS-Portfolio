using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Views;
using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;

namespace Althaf.Web.Pages.Admin;

public class IndexModel : DashboardPageModel
{
    private readonly IPortfolioProjectQueryService _portfolioProjectQueryService;
    private readonly IPortfolioCategoryQueryService _portfolioCategoryQueryService;
    private readonly IOfferingServiceQueryService _offeringServiceQueryService;
    private readonly IOfferingCategoryQueryService _offeringCategoryQueryService;

    public IReadOnlyList<MetricViewModel> MetricItems { get; private set; } = [];
    public IReadOnlyList<PortfolioProjectLookupResponse> RecentProjects { get; private set; } = [];
    public IReadOnlyList<OfferingServiceLookupResponse> RecentServices { get; private set; } = [];

    public IndexModel(
        IUserContext userContext,
        INotyfService notyfService,
        IAuthorizationService authorizationService,
        IPortfolioProjectQueryService portfolioProjectQueryService,
        IPortfolioCategoryQueryService portfolioCategoryQueryService,
        IOfferingServiceQueryService offeringServiceQueryService,
        IOfferingCategoryQueryService offeringCategoryQueryService)
        : base(userContext, notyfService, authorizationService)
    {
        _portfolioProjectQueryService = portfolioProjectQueryService;
        _portfolioCategoryQueryService = portfolioCategoryQueryService;
        _offeringServiceQueryService = offeringServiceQueryService;
        _offeringCategoryQueryService = offeringCategoryQueryService;
    }

    public async Task OnGetAsync(CancellationToken cancellationToken = default)
    {
        var projectsRes = await _portfolioProjectQueryService.GetLookupListAsync(1, 5, cancellationToken);
        var portfolioCatsRes = await _portfolioCategoryQueryService.GetLookupListAsync(1, 50, cancellationToken);
        var servicesRes = await _offeringServiceQueryService.GetLookupListAsync(1, 5, cancellationToken);
        var offeringCatsRes = await _offeringCategoryQueryService.GetLookupListAsync(1, 50, cancellationToken);

        var totalProjects = projectsRes.IsSuccess && projectsRes.Value is not null ? projectsRes.Value.TotalCount : 0;
        RecentProjects = projectsRes.IsSuccess && projectsRes.Value is not null ? projectsRes.Value.Items : [];
        var publishedInRecent = RecentProjects.Count(p => p.IsPublished);

        var totalPortfolioCats = portfolioCatsRes.IsSuccess && portfolioCatsRes.Value is not null ? portfolioCatsRes.Value.TotalCount : 0;
        var activePortfolioCats = portfolioCatsRes.IsSuccess && portfolioCatsRes.Value is not null
            ? portfolioCatsRes.Value.Items.Count(c => c.IsActive)
            : 0;

        var totalServices = servicesRes.IsSuccess && servicesRes.Value is not null ? servicesRes.Value.TotalCount : 0;
        RecentServices = servicesRes.IsSuccess && servicesRes.Value is not null ? servicesRes.Value.Items : [];

        var totalOfferingCats = offeringCatsRes.IsSuccess && offeringCatsRes.Value is not null ? offeringCatsRes.Value.TotalCount : 0;
        var activeOfferingCats = offeringCatsRes.IsSuccess && offeringCatsRes.Value is not null
            ? offeringCatsRes.Value.Items.Count(c => c.IsActive)
            : 0;

        MetricItems =
        [
            new MetricViewModel
            {
                Title = "Total Projek",
                Value = totalProjects.ToString(),
                Subtitle = $"{publishedInRecent} terbaru dipublikasikan",
                Description = "Jumlah seluruh projek portfolio yang tersimpan di CMS.",
                Icon = "kanban",
                Accent = totalProjects > 0 ? "success" : "warning",
                ShowDetailAction = true
            },
            new MetricViewModel
            {
                Title = "Kategori Portfolio",
                Value = totalPortfolioCats.ToString(),
                Subtitle = $"{activePortfolioCats} kategori aktif",
                Description = "Jumlah kategori yang digunakan untuk mengelompokkan projek.",
                Icon = "folders",
                Accent = activePortfolioCats > 0 ? "success" : "warning",
                ShowDetailAction = true
            },
            new MetricViewModel
            {
                Title = "Jasa Developer",
                Value = totalServices.ToString(),
                Subtitle = "Paket jasa tersedia",
                Description = "Jumlah paket jasa developer yang ditawarkan.",
                Icon = "briefcase",
                Accent = totalServices > 0 ? "success" : "warning",
                ShowDetailAction = true
            },
            new MetricViewModel
            {
                Title = "Kategori Jasa",
                Value = totalOfferingCats.ToString(),
                Subtitle = $"{activeOfferingCats} kategori aktif",
                Description = "Jumlah kategori jasa developer di CMS.",
                Icon = "squares-four",
                Accent = activeOfferingCats > 0 ? "success" : "warning",
                ShowDetailAction = true
            }
        ];
    }
}
