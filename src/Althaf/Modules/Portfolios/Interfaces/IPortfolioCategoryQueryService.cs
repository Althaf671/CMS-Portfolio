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

public interface IPortfolioCategoryQueryService
{
    public Task<Result<PortfolioCategoryDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken);

    public Task<Result<PortfolioCategoryDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken);

    public Task<Result<PortfolioCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    public Task<Result<IReadOnlyList<PortfolioCategoryOptionResponse>>> GetOptionAsync(
        CancellationToken cancellationToken);

    public Task<Result<PortfolioMetricResponse>> GetMetricAsync(
        CancellationToken cancellationToken);
}