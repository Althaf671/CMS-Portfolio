using Althaf.Web.Modules.Offerings.Common.Errors;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Offerings.Services;

internal sealed class OfferingServiceQueryService : IOfferingServiceQueryService
{
    private readonly IApplicationDbContext _dbContext;

    public OfferingServiceQueryService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<OfferingServiceDetailResponse>> GetByIdAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var res = await ServiceDetailQuery()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<OfferingServiceDetailResponse>.Failure(OfferingServiceError.NotFound);

        return Result<OfferingServiceDetailResponse>.Success(res);
    }

    public async Task<Result<OfferingServiceDetailResponse>> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken)
    {
        var res = await ServiceDetailQuery()
            .Where(x => x.Slug == slug)
            .FirstOrDefaultAsync(cancellationToken);

        if (res is null)
            return Result<OfferingServiceDetailResponse>.Failure(OfferingServiceError.NotFound);

        return Result<OfferingServiceDetailResponse>.Success(res);
    }

    public async Task<Result<OfferingServiceLookupListResponse>> GetLookupListAsync(
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from pkg in _dbContext.OfferingServices.AsNoTracking()
            join cat in _dbContext.OfferingCategories.AsNoTracking()
                on pkg.OfferingCategoryId equals cat.Id
            orderby
                pkg.DisplayOrder,
                pkg.Name,
                pkg.CreatedAt,
                pkg.Id
            select new OfferingServiceLookupResponse
            {
                Id = pkg.Id,
                Slug = pkg.Slug,
                Name = pkg.Name,
                ShortCode = pkg.ShortCode,
                OfferingCategoryName = cat.Name,
                Price = pkg.Price,
                DurationInMinutes = pkg.DurationInMinutes,
                IsFeatured = pkg.IsFeatured,
                IsPopular = pkg.IsPopular,
                BadgeText = pkg.BadgeText,
                DisplayOrder = pkg.DisplayOrder,
                IsActive = pkg.IsActive,
                OpenedCount = pkg.OpenedCount
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<OfferingServiceLookupListResponse>.Success(
            new OfferingServiceLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    public async Task<Result<OfferingServiceLookupListResponse>> GetLookupListByServiceIdAsync(
        string serviceId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query =
            from pkg in _dbContext.OfferingServices.AsNoTracking()
            join cat in _dbContext.OfferingCategories.AsNoTracking()
                on pkg.OfferingCategoryId equals cat.Id
            where pkg.OfferingCategoryId == serviceId
            orderby
                pkg.DisplayOrder,
                pkg.Name,
                pkg.CreatedAt,
                pkg.Id
            select new OfferingServiceLookupResponse
            {
                Id = pkg.Id,
                Slug = pkg.Slug,
                Name = pkg.Name,
                ShortCode = pkg.ShortCode,
                OfferingCategoryName = cat.Name,
                Price = pkg.Price,
                DurationInMinutes = pkg.DurationInMinutes,
                IsFeatured = pkg.IsFeatured,
                IsPopular = pkg.IsPopular,
                BadgeText = pkg.BadgeText,
                DisplayOrder = pkg.DisplayOrder,
                IsActive = pkg.IsActive,
                OpenedCount = pkg.OpenedCount
            };

        var totalCount = await query.CountAsync(cancellationToken);

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return Result<OfferingServiceLookupListResponse>.Success(
            new OfferingServiceLookupListResponse
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            });
    }

    private IQueryable<OfferingServiceDetailResponse> ServiceDetailQuery()
        => from pkg in _dbContext.OfferingServices.AsNoTracking()
           join cat in _dbContext.OfferingCategories.AsNoTracking()
               on pkg.OfferingCategoryId equals cat.Id
           select new OfferingServiceDetailResponse
           {
               Id = pkg.Id,
               UpdatedAt = pkg.UpdatedAt,
               CreatedAt = pkg.CreatedAt,
               Name = pkg.Name,
               ShortCode = pkg.ShortCode,
               Slug = pkg.Slug,
               Tagline = pkg.Tagline,
               Description = pkg.Description,
               Image = pkg.Image,
               Price = pkg.Price,
               DurationInMinutes = pkg.DurationInMinutes,
               MaxParticipant = pkg.MaxParticipant,
               Inclusions = pkg.Inclusions,
               DeliveryEstimate = pkg.DeliveryEstimate,
               RevisionLimit = pkg.RevisionLimit,
               SupportDurationDays = pkg.SupportDurationDays,
               TechStack = pkg.TechStack,
               Deliverables = pkg.Deliverables,
               TermsAndConditions = pkg.TermsAndConditions,
               ContactEmail = pkg.ContactEmail,
               ContactPhoneNumber = pkg.ContactPhoneNumber,
               IsFeatured = pkg.IsFeatured,
               IsPopular = pkg.IsPopular,
               BadgeText = pkg.BadgeText,
               MetaTitle = pkg.MetaTitle,
               MetaDescription = pkg.MetaDescription,
               DisplayOrder = pkg.DisplayOrder,
               IsActive = pkg.IsActive,
               OpenedCount = pkg.OpenedCount,
               OfferingCategoryId = pkg.OfferingCategoryId,
               OfferingCategoryName = cat.Name
           };
}
