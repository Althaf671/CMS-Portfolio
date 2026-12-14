using Althaf.Web.Modules.Offerings.Common.Errors;
using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Constants;
using Althaf.Web.SharedKernel.Errors;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Offerings.Services;

internal sealed class OfferingCategoryCommandService : IOfferingCategoryCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public OfferingCategoryCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result> CreateAsync(
        CreateOfferingCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var formErrors = new List<Error>();

        request.Name = request.Name.Trim().ToPascalCaseWithSpaces();
        request.Slug = request.Slug.Trim().ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        var nameDuplicated = await _dbContext.OfferingCategories
            .AnyAsync(x => x.Name == request.Name, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(OfferingCategoryError.NameDuplicated);

        var slugDuplicated = await _dbContext.OfferingCategories
            .AnyAsync(x => x.Slug == request.Slug, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(OfferingCategoryError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.OfferingCategories
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(OfferingCategoryError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var imgResult = await _storageService.UploadAsync(
            request.ImageFile,
            FileStorageConstant.Directory.PublicDisplay,
            cancellationToken);
        if (imgResult.IsFailure)
            return Result.Failure(imgResult.Error);

        var imgMetadata = FileMetadata.Create(
            imgResult.Value!.PublicId,
            new Uri(imgResult.Value.Url));
        if (imgMetadata.IsFailure)
            return Result.Failure(imgMetadata.Error);

        var srvce = OfferingCategory.Create(
            name: request.Name,
            slug: request.Slug,
            description: request.Description,
            shortCode: request.ShortCode,
            tagline: request.Tagline,
            iconName: request.IconName,
            isFeatured: request.IsFeatured,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            startingPrice: request.StartingPrice,
            deliveryEstimate: request.DeliveryEstimate,
            ctaLabel: request.CtaLabel,
            ctaUrl: request.CtaUrl,
            badgeText: request.BadgeText,
            targetAudience: request.TargetAudience,
            image: imgMetadata.Value!,
            type: request.Type,
            requiresSchedule: request.RequiresSchedule,
            displayOrder: request.DisplayOrder);

        if (srvce.IsFailure)
            return Result.Failure(srvce.Error);

        _dbContext.OfferingCategories.Add(srvce.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result> EditAsync(
        string id,
        EditOfferingCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var existingSrvce = await _dbContext.OfferingCategories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingSrvce is null)
            return Result.Failure(OfferingCategoryError.NotFound);

        var formErrors = new List<Error>();

        request.Name = request.Name.Trim().ToPascalCaseWithSpaces();
        request.Slug = request.Slug.Trim().ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        var nameDuplicated = await _dbContext.OfferingCategories
            .AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(OfferingCategoryError.NameDuplicated);

        var slugDuplicated = await _dbContext.OfferingCategories
            .AnyAsync(x => x.Slug == request.Slug && x.Id != id, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(OfferingCategoryError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.OfferingCategories
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder && x.Id != id, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(OfferingCategoryError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var result = existingSrvce.Rename(request.Name)
            .Bind(() => existingSrvce.ChangeShortCode(request.ShortCode))
            .Bind(() => existingSrvce.ChangeSlug(request.Slug))
            .Bind(() => existingSrvce.UpdateTagline(request.Tagline))
            .Bind(() => existingSrvce.ChangeIconName(request.IconName))
            .BindIf(request.IsFeatured is true, existingSrvce.MarkAsFeatured)
            .BindIf(request.IsFeatured is false, existingSrvce.UnmarkAsFeatured)
            .Bind(() => existingSrvce.UpdateMetaTitle(request.MetaTitle))
            .Bind(() => existingSrvce.UpdateMetaDescription(request.MetaDescription))
            .Bind(() => existingSrvce.UpdateStartingPrice(request.StartingPrice))
            .Bind(() => existingSrvce.UpdateDeliveryEstimate(request.DeliveryEstimate))
            .Bind(() => existingSrvce.UpdateCta(request.CtaLabel, request.CtaUrl))
            .Bind(() => existingSrvce.UpdateBadgeText(request.BadgeText))
            .Bind(() => existingSrvce.UpdateTargetAudience(request.TargetAudience))
            .Bind(() => existingSrvce.UpdateDescription(request.Description))
            .Bind(() => existingSrvce.ChangeType(request.Type))
            .Bind(() => existingSrvce.Reorder(request.DisplayOrder))
            .BindIf(request.RequiresSchedule is true, existingSrvce.RequireSchedule)
            .BindIf(request.RequiresSchedule is false, existingSrvce.UnrequireSchedule)
            .BindIf(request.IsActive is true, existingSrvce.Activate)
            .BindIf(request.IsActive is false, existingSrvce.Deactivate);

        if (result.IsFailure)
            return result;

        if (request.ImageFile is not null)
        {
            var imgResult = await _storageService.UploadAsync(
                request.ImageFile,
                FileStorageConstant.Directory.PublicDisplay,
                cancellationToken);
            if (imgResult.IsFailure)
                return Result.Failure(imgResult.Error);

            var imgMetadata = FileMetadata.Create(
                imgResult.Value!.PublicId,
                new Uri(imgResult.Value.Url));
            if (imgMetadata.IsFailure)
                return Result.Failure(imgMetadata.Error);

            result = result.Bind(() => existingSrvce.ChangeCoverImage(imgMetadata.Value!));
            if (result.IsFailure)
                return Result.Failure(result.Error);
        }

        if (result.IsIdempotent)
            return Result.Idempotance;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result> DeleteAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var existingSrvce = await _dbContext.OfferingCategories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingSrvce is null)
            return Result.Failure(OfferingCategoryError.NotFound);

        var deleted = existingSrvce.Delete();
        if (deleted.IsIdempotent)
            return Result.Idempotance;
        if (deleted.IsFailure)
            return Result.Failure(deleted.Error);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
