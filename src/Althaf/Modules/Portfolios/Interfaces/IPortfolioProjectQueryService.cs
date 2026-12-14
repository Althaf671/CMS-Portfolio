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

public interface IPortfolioProjectQueryService
{
    public Task<Result<PortfolioProjectDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    public Task<Result<PortfolioProjectDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    public Task<Result<PortfolioProjectDetailResponse>> GetByCategoryIdAsync(
        string categoryId,
        CancellationToken cancellationToken);

    public Task<Result<PortfolioProjectLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    public Task<Result<PortfolioProjectLookupListResponse>> GetLookupListByCategoryIdAsync(
        string categoryId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}