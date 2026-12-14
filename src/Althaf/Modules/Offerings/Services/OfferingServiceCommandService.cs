using Althaf.Web.Modules.Offerings.Common.Errors;
using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.Modules.Offerings.Interfaces;
using Althaf.Web.Modules.Offerings.Models;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Constants;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.Errors;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Althaf.Web.Modules.Offerings.Services;

internal sealed class OfferingServiceCommandService : IOfferingServiceCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public OfferingServiceCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result> CreateAsync(
        CreateOfferingServiceRequest request,
        CancellationToken cancellationToken)
    {
        var formErrors = new List<Error>();

        request.Name = request.Name.Trim().ToPascalCaseWithSpaces();
        request.Slug = request.Slug.Trim().ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);
        request.Deliverables = string.IsNullOrWhiteSpace(request.Deliverables) ? null : RichTextHelper.SanitizeJson(request.Deliverables);
        request.TermsAndConditions = string.IsNullOrWhiteSpace(request.TermsAndConditions) ? null : RichTextHelper.SanitizeJson(request.TermsAndConditions);

        var categoryExists = await _dbContext.OfferingCategories
            .AnyAsync(x => x.Id == request.OfferingCategoryId, cancellationToken);
        if (!categoryExists)
            formErrors.Add(OfferingServiceError.SelectedServiceDoesNotExist);

        var nameDuplicated = await _dbContext.OfferingServices
            .AnyAsync(x => x.Name == request.Name, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(OfferingServiceError.NameDuplicated);

        var slugDuplicated = await _dbContext.OfferingServices
            .AnyAsync(x => x.Slug == request.Slug, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(OfferingServiceError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.OfferingServices
            .AnyAsync(x => x.OfferingCategoryId == request.OfferingCategoryId && x.DisplayOrder == request.DisplayOrder, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(OfferingServiceError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var price = Money.Create(request.Price, Currency.IDR);
        if (price.IsFailure)
            return Result.Failure(price.Error);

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

        var package = OfferingService.Create(
            offeringCategoryId: request.OfferingCategoryId,
            name: request.Name,
            shortCode: request.ShortCode,
            slug: request.Slug,
            tagline: request.Tagline,
            description: request.Description,
            image: imgMetadata.Value!,
            price: price.Value!,
            durationInMinutes: request.DurationInMinutes,
            maxParticipant: request.MaxParticipant,
            inclusions: request.Inclusions,
            deliveryEstimate: request.DeliveryEstimate,
            revisionLimit: request.RevisionLimit,
            supportDurationDays: request.SupportDurationDays,
            techStack: request.TechStack,
            deliverables: request.Deliverables,
            termsAndConditions: request.TermsAndConditions,
            contactEmail: request.ContactEmail,
            contactPhoneNumber: request.ContactPhoneNumber,
            isFeatured: request.IsFeatured,
            isPopular: request.IsPopular,
            badgeText: request.BadgeText,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            displayOrder: request.DisplayOrder);

        if (package.IsFailure)
            return Result.Failure(package.Error);

        _dbContext.OfferingServices.Add(package.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result> EditAsync(
        string id,
        EditOfferingServiceRequest request,
        CancellationToken cancellationToken)
    {
        var existingPackage = await _dbContext.OfferingServices
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingPackage is null)
            return Result.Failure(OfferingServiceError.NotFound);

        var formErrors = new List<Error>();

        request.Name = request.Name.Trim().ToPascalCaseWithSpaces();
        request.Slug = request.Slug.Trim().ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);
        request.Deliverables = string.IsNullOrWhiteSpace(request.Deliverables) ? null : RichTextHelper.SanitizeJson(request.Deliverables);
        request.TermsAndConditions = string.IsNullOrWhiteSpace(request.TermsAndConditions) ? null : RichTextHelper.SanitizeJson(request.TermsAndConditions);

        var targetCategoryId = string.IsNullOrWhiteSpace(request.OfferingCategoryId)
            ? existingPackage.OfferingCategoryId
            : request.OfferingCategoryId;

        if (!string.IsNullOrWhiteSpace(request.OfferingCategoryId))
        {
            var categoryExists = await _dbContext.OfferingCategories
                .AnyAsync(x => x.Id == request.OfferingCategoryId, cancellationToken);
            if (!categoryExists)
                formErrors.Add(OfferingServiceError.SelectedServiceDoesNotExist);
        }

        var nameDuplicated = await _dbContext.OfferingServices
            .AnyAsync(x => x.Name == request.Name && x.Id != id, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(OfferingServiceError.NameDuplicated);

        var slugDuplicated = await _dbContext.OfferingServices
            .AnyAsync(x => x.Slug == request.Slug && x.Id != id, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(OfferingServiceError.SlugDuplicated);

        var displayOrderConflicted = await _dbContext.OfferingServices
            .AnyAsync(x => x.OfferingCategoryId == targetCategoryId && x.DisplayOrder == request.DisplayOrder && x.Id != id, cancellationToken);
        if (displayOrderConflicted)
            formErrors.Add(OfferingServiceError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var price = Money.Create(request.Price, Currency.IDR);
        if (price.IsFailure)
            return Result.Failure(price.Error);

        var result = existingPackage.Rename(request.Name)
            .Bind(() => existingPackage.ChangeShortCode(request.ShortCode))
            .Bind(() => existingPackage.ChangeSlug(request.Slug))
            .Bind(() => existingPackage.UpdateTagline(request.Tagline))
            .Bind(() => existingPackage.UpdateDescription(request.Description))
            .Bind(() => existingPackage.UpdatePrice(price.Value!))
            .Bind(() => existingPackage.UpdateDuration(request.DurationInMinutes))
            .Bind(() => existingPackage.UpdateMaxParticipant(request.MaxParticipant))
            .Bind(() => existingPackage.UpdateInclusions(request.Inclusions))
            .Bind(() => existingPackage.UpdateDeliveryEstimate(request.DeliveryEstimate))
            .Bind(() => existingPackage.UpdateRevisionLimit(request.RevisionLimit))
            .Bind(() => existingPackage.UpdateSupportDuration(request.SupportDurationDays))
            .Bind(() => existingPackage.UpdateTechStack(request.TechStack))
            .Bind(() => existingPackage.UpdateDeliverables(request.Deliverables))
            .Bind(() => existingPackage.UpdateTermsAndConditions(request.TermsAndConditions))
            .Bind(() => existingPackage.UpdateContactInfo(request.ContactEmail, request.ContactPhoneNumber))
            .BindIf(request.IsFeatured is true, existingPackage.MarkAsFeatured)
            .BindIf(request.IsFeatured is false, existingPackage.UnmarkAsFeatured)
            .BindIf(request.IsPopular is true, existingPackage.MarkAsPopular)
            .BindIf(request.IsPopular is false, existingPackage.UnmarkAsPopular)
            .Bind(() => existingPackage.UpdateBadgeText(request.BadgeText))
            .Bind(() => existingPackage.UpdateMetaTitle(request.MetaTitle))
            .Bind(() => existingPackage.UpdateMetaDescription(request.MetaDescription))
            .Bind(() => existingPackage.Reorder(request.DisplayOrder))
            .BindIf(!string.IsNullOrWhiteSpace(request.OfferingCategoryId), () => existingPackage.MoveToCategory(targetCategoryId))
            .BindIf(request.IsActive is true, existingPackage.Activate)
            .BindIf(request.IsActive is false, existingPackage.Deactivate);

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

            result = result.Bind(() => existingPackage.ChangeCoverImage(imgMetadata.Value!));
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
        var existingPackage = await _dbContext.OfferingServices
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingPackage is null)
            return Result.Failure(OfferingServiceError.NotFound);

        var deleted = existingPackage.Delete();
        if (deleted.IsIdempotent)
            return Result.Idempotance;
        if (deleted.IsFailure)
            return Result.Failure(deleted.Error);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    private static List<string> ParseTechStack(string? input)
        => string.IsNullOrWhiteSpace(input)
            ? []
            : input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
