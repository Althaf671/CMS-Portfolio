

using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Offerings.Interfaces;

public interface IOfferingServiceQueryService
{
    public Task<Result<OfferingServiceDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    public Task<Result<OfferingServiceDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    public Task<Result<OfferingServiceLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    public Task<Result<OfferingServiceLookupListResponse>> GetLookupListByServiceIdAsync(
        string serviceId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}