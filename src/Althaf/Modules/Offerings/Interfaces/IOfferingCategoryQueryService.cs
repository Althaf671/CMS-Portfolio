

using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Offerings.Interfaces;

public interface IOfferingCategoryQueryService
{
    public Task<Result<OfferingCategoryDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    public Task<Result<OfferingCategoryDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    public Task<Result<OfferingCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    public Task<Result<IReadOnlyList<OfferingCategoryOptionResponse>>> GetOptionAsync(
        CancellationToken cancellationToken);

    public Task<Result<OfferingCategoryMetricResponse>> GetMetricAsync(
        CancellationToken cancellationToken);
}