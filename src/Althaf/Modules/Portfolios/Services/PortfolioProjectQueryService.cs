/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Common.Errors;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Portfolios.Services;

internal sealed class PortfolioProjectQueryService : IPortfolioProjectQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public PortfolioProjectQueryService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<PortfolioProjectDetailResponse>> GetByCategoryIdAsync(
        string categoryId,
        CancellationToken cancellationToken)
    {
        var res = await ProjectDetailQuery()
            .Where(x => x.PortfolioCategoryId == categoryId)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<PortfolioProjectDetailResponse>.Failure(PortfolioProjectError.NotFound);

        return Result<PortfolioProjectDetailResponse>.Success(res);
    }

    public async Task<Result<PortfolioProjectDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var res = await ProjectDetailQuery()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<PortfolioProjectDetailResponse>.Failure(PortfolioProjectError.NotFound);

        return Result<PortfolioProjectDetailResponse>.Success(res);
    }

    public async Task<Result<PortfolioProjectDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken)
    {
        var res = await ProjectDetailQuery()
            .Where(x => x.Slug == slug)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<PortfolioProjectDetailResponse>.Failure(PortfolioProjectError.NotFound);

        return Result<PortfolioProjectDetailResponse>.Success(res);
    }

    public async Task<Result<PortfolioProjectLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from item in _dbContext.PortfolioProjects.AsNoTracking()
            join cat in _dbContext.PortfolioCategories.AsNoTracking()
                on item.PortfolioCategoryId equals cat.Id
            orderby
                item.DisplayOrder,
                item.Title,
                item.CreatedAt,
                item.Id
            select new PortfolioProjectLookupResponse
            {
                Id = item.Id,
                Slug = item.Slug,
                Title = item.Title,
                Image = item.Image,
                PortfolioCategoryId = item.PortfolioCategoryId,
                PortfolioCategoryName = cat.Name,
                Status = item.Status,
                IsFeatured = item.IsFeatured,
                DisplayOrder = item.DisplayOrder,
                ViewCount = item.ViewCount,
                IsPublished = item.IsPublished,
                CreatedAt = item.CreatedAt
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<PortfolioProjectLookupListResponse>.Success(
            new PortfolioProjectLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    public async Task<Result<PortfolioProjectLookupListResponse>> GetLookupListByCategoryIdAsync(
        string categoryId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from item in _dbContext.PortfolioProjects.AsNoTracking()
            join cat in _dbContext.PortfolioCategories.AsNoTracking()
                on item.PortfolioCategoryId equals cat.Id
            where item.PortfolioCategoryId == categoryId
            orderby
                item.DisplayOrder,
                item.Title,
                item.CreatedAt,
                item.Id
            select new PortfolioProjectLookupResponse
            {
                Id = item.Id,
                Slug = item.Slug,
                Title = item.Title,
                Image = item.Image,
                PortfolioCategoryId = item.PortfolioCategoryId,
                PortfolioCategoryName = cat.Name,
                Status = item.Status,
                IsFeatured = item.IsFeatured,
                DisplayOrder = item.DisplayOrder,
                ViewCount = item.ViewCount,
                IsPublished = item.IsPublished,
                CreatedAt = item.CreatedAt
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<PortfolioProjectLookupListResponse>.Success(
            new PortfolioProjectLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    private IQueryable<PortfolioProjectDetailResponse> ProjectDetailQuery()
        => from item in _dbContext.PortfolioProjects.AsNoTracking()
           join cat in _dbContext.PortfolioCategories.AsNoTracking()
               on item.PortfolioCategoryId equals cat.Id
           select new PortfolioProjectDetailResponse
           {
               Id = item.Id,
               UpdatedAt = item.UpdatedAt,
               CreatedAt = item.CreatedAt,
               Title = item.Title,
               Slug = item.Slug,
               Tagline = item.Tagline,
               ClientName = item.ClientName,
               Role = item.Role,
               TechStack = item.TechStack,
               LiveOrRepoUrl = item.LiveOrRepoUrl,
               StartedAt = item.StartedAt,
               CompletedAt = item.CompletedAt,
               IsFeatured = item.IsFeatured,
               MetaTitle = item.MetaTitle,
               MetaDescription = item.MetaDescription,
               Description = item.Description,
               Status = item.Status,
               CaseStudy = item.CaseStudy,
               KeyFeatures = item.KeyFeatures,
               VideoDemoUrl = item.VideoDemoUrl,
               Image = item.Image,
               IsPublished = item.IsPublished,
               DisplayOrder = item.DisplayOrder,
               ViewCount = item.ViewCount,
               PortfolioCategoryId = item.PortfolioCategoryId,
               PortfolioCategoryName = cat.Name
           };
}
