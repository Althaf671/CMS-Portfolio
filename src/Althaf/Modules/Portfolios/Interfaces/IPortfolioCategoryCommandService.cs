/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Portfolios.Interfaces;

public interface IPortfolioCategoryCommandService
{
    public Task<Result> CreateAsync(
        CreatePortfolioCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result> EditAsync(
        string id,
        EditPortfolioCategoryRequest request,
        CancellationToken cancellationToken);

    public Task<Result> DeleteAsync(
        string id,
        CancellationToken cancellationToken);
}