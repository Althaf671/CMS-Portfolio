using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Althaf.Web.Pages;

public class PortfolioModel(IPortfolioProjectQueryService projectQueryService) : PageModel
{
    public List<PortfolioProjectDetailResponse> Projects { get; private set; } = [];
    public List<string> Categories { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var lookupResult = await projectQueryService.GetLookupListAsync(1, 50, cancellationToken);

        if (!lookupResult.IsSuccess || lookupResult.Value is null)
        {
            return;
        }

        var publishedItems = lookupResult.Value.Items
            .Where(x => x.IsPublished)
            .OrderBy(x => x.DisplayOrder)
            .ToList();

        foreach (var item in publishedItems)
        {
            var detailResult = await projectQueryService.GetBySlugAsync(item.Slug, cancellationToken);
            if (detailResult.IsSuccess && detailResult.Value is not null)
            {
                Projects.Add(detailResult.Value);
            }
        }

        Categories = Projects
            .Select(p => p.PortfolioCategoryName)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();
    }
}
