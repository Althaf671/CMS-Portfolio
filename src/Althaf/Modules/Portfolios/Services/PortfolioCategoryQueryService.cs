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

internal sealed class PortfolioCategoryQueryService : IPortfolioCategoryQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public PortfolioCategoryQueryService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<PortfolioCategoryDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var res = await (
            from cat in _dbContext.PortfolioCategories.AsNoTracking()
            join off in _dbContext.OfferingCategories.AsNoTracking()
                on cat.RelatedOfferingCategoryId equals off.Id into offGroup
            from offering in offGroup.DefaultIfEmpty()
            where cat.Id == id
            select new PortfolioCategoryDetailResponse
            {
                Id = cat.Id,
                UpdatedAt = cat.UpdatedAt,
                CreatedAt = cat.CreatedAt,
                Name = cat.Name,
                ShortCode = cat.ShortCode,
                Slug = cat.Slug,
                DisplayOrder = cat.DisplayOrder,
                IsFeatured = cat.IsFeatured,
                MetaTitle = cat.MetaTitle,
                MetaDescription = cat.MetaDescription,
                TagLine = cat.TagLine,
                IconName = cat.IconName,
                BadgeText = cat.BadgeText,
                Description = cat.Description,
                Image = cat.Image,
                IsActive = cat.IsActive,
                RelatedOfferingCategoryId = cat.RelatedOfferingCategoryId,
                RelatedOfferingCategoryName = offering != null ? offering.Name : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<PortfolioCategoryDetailResponse>.Failure(PortfolioCategoryError.NotFound);

        return Result<PortfolioCategoryDetailResponse>.Success(res);
    }

    public async Task<Result<PortfolioCategoryDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken)
    {
        var res = await (
            from cat in _dbContext.PortfolioCategories.AsNoTracking()
            join off in _dbContext.OfferingCategories.AsNoTracking()
                on cat.RelatedOfferingCategoryId equals off.Id into offGroup
            from offering in offGroup.DefaultIfEmpty()
            where cat.Slug == slug
            select new PortfolioCategoryDetailResponse
            {
                Id = cat.Id,
                UpdatedAt = cat.UpdatedAt,
                CreatedAt = cat.CreatedAt,
                Name = cat.Name,
                ShortCode = cat.ShortCode,
                Slug = cat.Slug,
                DisplayOrder = cat.DisplayOrder,
                IsFeatured = cat.IsFeatured,
                MetaTitle = cat.MetaTitle,
                MetaDescription = cat.MetaDescription,
                TagLine = cat.TagLine,
                IconName = cat.IconName,
                BadgeText = cat.BadgeText,
                Description = cat.Description,
                Image = cat.Image,
                IsActive = cat.IsActive,
                RelatedOfferingCategoryId = cat.RelatedOfferingCategoryId,
                RelatedOfferingCategoryName = offering != null ? offering.Name : null
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<PortfolioCategoryDetailResponse>.Failure(PortfolioCategoryError.NotFound);

        return Result<PortfolioCategoryDetailResponse>.Success(res);
    }

    public async Task<Result<PortfolioCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from cat in _dbContext.PortfolioCategories.AsNoTracking()
            join off in _dbContext.OfferingCategories.AsNoTracking()
                on cat.RelatedOfferingCategoryId equals off.Id into offGroup
            from offering in offGroup.DefaultIfEmpty()
            orderby
                cat.DisplayOrder,
                cat.Name,
                cat.CreatedAt,
                cat.Id
            select new PortfolioCategoryLookupResponse
            {
                Id = cat.Id,
                Name = cat.Name,
                ShortCode = cat.ShortCode,
                Slug = cat.Slug,
                DisplayOrder = cat.DisplayOrder,
                IsFeatured = cat.IsFeatured,
                BadgeText = cat.BadgeText,
                IsActive = cat.IsActive,
                RelatedOfferingCategoryName = offering != null ? offering.Name : null,
                Image = cat.Image,
                CreatedAt = cat.CreatedAt,
                UpdatedAt = cat.UpdatedAt
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<PortfolioCategoryLookupListResponse>.Success(
            new PortfolioCategoryLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    public async Task<Result<PortfolioMetricResponse>> GetMetricAsync(
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

        var items = _dbContext.PortfolioProjects.AsNoTracking();
        var categories = _dbContext.PortfolioCategories.AsNoTracking();

        var data = await (
            from root in _dbContext.ApplicationUsers.AsNoTracking().Take(1)
            select new PortfolioMetricResponse
            {
                TotalItemCount = items.Count(),
                ItemsThisMonthCount = items.Count(x => x.CreatedAt >= monthStart),
                PublishedItemCount = items.Count(x => x.IsPublished),
                DraftItemCount = items.Count(x => !x.IsPublished),
                ActiveCategoryCount = categories.Count(x => x.IsActive),
                EmptyActiveCategoryCount = categories.Count(c =>
                    c.IsActive && !items.Any(i => i.PortfolioCategoryId == c.Id && i.IsPublished))
            })
            .FirstOrDefaultAsync(cancellationToken)
        ?? new PortfolioMetricResponse();

        return Result<PortfolioMetricResponse>.Success(data);
    }

    public async Task<Result<IReadOnlyList<PortfolioCategoryOptionResponse>>> GetOptionAsync(
        CancellationToken cancellationToken)
    {
        var res = await (
            from cat in _dbContext.PortfolioCategories.AsNoTracking()
            where cat.IsActive
            orderby cat.DisplayOrder, cat.Name
            select new PortfolioCategoryOptionResponse
            {
                Id = cat.Id,
                Name = cat.Name
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<PortfolioCategoryOptionResponse>>.Success(res);
    }
}
