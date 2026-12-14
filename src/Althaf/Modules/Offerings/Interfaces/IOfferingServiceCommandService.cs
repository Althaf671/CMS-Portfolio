

using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Offerings.Interfaces;

public interface IOfferingServiceCommandService
{
    public Task<Result> CreateAsync(
        CreateOfferingServiceRequest request,
        CancellationToken cancellationToken);

    public Task<Result> EditAsync(
        string id,
        EditOfferingServiceRequest request,
        CancellationToken cancellationToken);

    public Task<Result> DeleteAsync(
        string id,
        CancellationToken cancellationToken);
}