using Althaf.Web.Modules.Offerings.Common.Errors;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Offerings.Services;

internal sealed class OfferingCategoryQueryService : IOfferingCategoryQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public OfferingCategoryQueryService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<OfferingCategoryDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var res = await CategoryDetailQuery()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<OfferingCategoryDetailResponse>.Failure(OfferingCategoryError.NotFound);

        return Result<OfferingCategoryDetailResponse>.Success(res);
    }

    public async Task<Result<OfferingCategoryDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken)
    {
        var res = await CategoryDetailQuery()
            .Where(x => x.Slug == slug)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<OfferingCategoryDetailResponse>.Failure(OfferingCategoryError.NotFound);

        return Result<OfferingCategoryDetailResponse>.Success(res);
    }

    public async Task<Result<OfferingCategoryLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from srvce in _dbContext.OfferingCategories.AsNoTracking()
            orderby
                srvce.DisplayOrder,
                srvce.Name,
                srvce.CreatedAt,
                srvce.Id
            select new OfferingCategoryLookupResponse
            {
                Id = srvce.Id,
                Slug = srvce.Slug,
                Name = srvce.Name,
                ShortCode = srvce.ShortCode,
                Type = srvce.Type,
                IsFeatured = srvce.IsFeatured,
                BadgeText = srvce.BadgeText,
                RequiresSchedule = srvce.RequiresSchedule,
                DisplayOrder = srvce.DisplayOrder,
                IsActive = srvce.IsActive,
                CreatedAt = srvce.CreatedAt
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<OfferingCategoryLookupListResponse>.Success(
            new OfferingCategoryLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    public async Task<Result<OfferingCategoryMetricResponse>> GetMetricAsync(
        CancellationToken cancellationToken)
    {
        var srvce = _dbContext.OfferingCategories.AsNoTracking();
        var packages = _dbContext.OfferingServices.AsNoTracking();

        var data = await (
            from root in _dbContext.ApplicationUsers.AsNoTracking().Take(1)
            select new OfferingCategoryMetricResponse
            {
                TotalServiceCount = srvce.Count(),
                ServicesWithoutActivePackageCount = srvce.Count(s =>
                    !packages.Any(p => p.OfferingCategoryId == s.Id && p.IsActive)),
                ActivePackageCount = packages.Count(x => x.IsActive),
                ActiveScheduledPackageCount = (
                    from p in packages
                    join s in srvce on p.OfferingCategoryId equals s.Id
                    where p.IsActive && s.RequiresSchedule
                    select p).Count(),
                ActiveUnscheduledPackageCount = (
                    from p in packages
                    join s in srvce on p.OfferingCategoryId equals s.Id
                    where p.IsActive && !s.RequiresSchedule
                    select p).Count(),
                InactivePackageCount = packages.Count(x => !x.IsActive),
            })
            .FirstOrDefaultAsync(cancellationToken)
        ?? new OfferingCategoryMetricResponse();

        return Result<OfferingCategoryMetricResponse>.Success(data);
    }

    public async Task<Result<IReadOnlyList<OfferingCategoryOptionResponse>>> GetOptionAsync(
        CancellationToken cancellationToken)
    {
        var res = await (
            from srvce in _dbContext.OfferingCategories.AsNoTracking()
            where srvce.IsActive
            orderby srvce.DisplayOrder, srvce.Name
            select new OfferingCategoryOptionResponse
            {
                Id = srvce.Id,
                Name = srvce.Name
            })
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<OfferingCategoryOptionResponse>>.Success(res);
    }

    private IQueryable<OfferingCategoryDetailResponse> CategoryDetailQuery()
        => from srvce in _dbContext.OfferingCategories.AsNoTracking()
           select new OfferingCategoryDetailResponse
           {
               Id = srvce.Id,
               UpdatedAt = srvce.UpdatedAt,
               CreatedAt = srvce.CreatedAt,
               Name = srvce.Name,
               ShortCode = srvce.ShortCode,
               Slug = srvce.Slug,
               Tagline = srvce.Tagline,
               IconName = srvce.IconName,
               IsFeatured = srvce.IsFeatured,
               MetaTitle = srvce.MetaTitle,
               MetaDescription = srvce.MetaDescription,
               StartingPrice = srvce.StartingPrice,
               DeliveryEstimate = srvce.DeliveryEstimate,
               CtaLabel = srvce.CtaLabel,
               CtaUrl = srvce.CtaUrl,
               BadgeText = srvce.BadgeText,
               TargetAudience = srvce.TargetAudience,
               Description = srvce.Description,
               Image = srvce.Image,
               IsActive = srvce.IsActive,
               Type = srvce.Type,
               RequiresSchedule = srvce.RequiresSchedule,
               DisplayOrder = srvce.DisplayOrder
           };
}
