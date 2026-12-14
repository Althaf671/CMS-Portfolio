

using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Offerings.Interfaces;

public interface IOfferingCategoryCommandService
{
    public Task<Result> CreateAsync(
        CreateOfferingCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result> EditAsync(
        string id,
        EditOfferingCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result> DeleteAsync(
        string id,
        CancellationToken cancellationToken);
}