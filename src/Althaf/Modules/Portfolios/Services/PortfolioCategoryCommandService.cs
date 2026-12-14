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
using Althaf.Web.Modules.Portfolios.Domain.Entities;
using Althaf.Web.Modules.Portfolios.Interfaces;
using Althaf.Web.Modules.Portfolios.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Constants;
using Althaf.Web.SharedKernel.Errors;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Portfolios.Services;

internal sealed class PortfolioCategoryCommandService : IPortfolioCategoryCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public PortfolioCategoryCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result> CreateAsync(
        CreatePortfolioCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var formErrors = new List<Error>();

        request.Name = request.Name.ToPascalCaseWithSpaces();
        request.Slug = request.Slug.ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        var nameDuplicated = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.Name == request.Name, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(PortfolioCategoryError.NameDuplicated);

        var slugDuplicated = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.Slug == request.Slug, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(PortfolioCategoryError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(PortfolioCategoryError.DisplayOrderConflicted);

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

        var cat = PortfolioCategory.Create(
            request.Name,
            request.ShortCode,
            request.Slug,
            request.DisplayOrder,
            request.IsFeatured,
            request.MetaTitle,
            request.MetaDescription,
            request.TagLine,
            request.IconName,
            request.BadgeText,
            request.Description,
            imgMetadata.Value!,
            request.RelatedOfferingCategoryId);
        if (cat.IsFailure)
            return Result.Failure(cat.Error);

        _dbContext.PortfolioCategories.Add(cat.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result> EditAsync(
        string id,
        EditPortfolioCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var existingCategory = await _dbContext.PortfolioCategories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingCategory is null)
            return Result.Failure(PortfolioCategoryError.NotFound);

        var formErrors = new List<Error>();

        request.Name = request.Name.ToPascalCaseWithSpaces();
        request.Slug = request.Slug.ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        var nameDuplicated = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(PortfolioCategoryError.NameDuplicated);

        var slugDuplicated = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.Slug == request.Slug && x.Id != id, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(PortfolioCategoryError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder && x.Id != id, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(PortfolioCategoryError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var result = existingCategory.Rename(request.Name)
            .Bind(() => existingCategory.ChangeShortCode(request.ShortCode))
            .Bind(() => existingCategory.ChangeSlug(request.Slug))
            .Bind(() => existingCategory.Reorder(request.DisplayOrder))
            .Bind(() => existingCategory.UpdateMetaTitle(request.MetaTitle))
            .Bind(() => existingCategory.UpdateMetaDescription(request.MetaDescription))
            .Bind(() => existingCategory.UpdateTagLine(request.TagLine))
            .Bind(() => existingCategory.ChangeIconName(request.IconName))
            .Bind(() => existingCategory.UpdateBadgeText(request.BadgeText))
            .Bind(() => existingCategory.UpdateDescription(request.Description))
            .Bind(() => existingCategory.ChangeRelatedOfferingCategory(request.RelatedOfferingCategoryId))
            .BindIf(request.IsFeatured is true, existingCategory.MarkAsFeatured)
            .BindIf(request.IsFeatured is false, existingCategory.UnmarkAsFeatured)
            .BindIf(request.IsActive is true, existingCategory.Activate)
            .BindIf(request.IsActive is false, existingCategory.Deactivate);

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

            result = result.Bind(() => existingCategory.ChangeCoverImage(imgMetadata.Value!));
            if (result.IsFailure)
                return result;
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
        var existingCategory = await _dbContext.PortfolioCategories
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingCategory is null)
            return Result.Failure(PortfolioCategoryError.NotFound);

        var currInUse = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.PortfolioCategoryId == id, cancellationToken);
        if (currInUse)
            return Result.Failure(PortfolioCategoryError.CantDeleteCurrentlyInUse);

        var deleted = existingCategory.Delete();
        if (deleted.IsIdempotent)
            return Result.Idempotance;
        if (deleted.IsFailure)
            return Result.Failure(deleted.Error);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}
