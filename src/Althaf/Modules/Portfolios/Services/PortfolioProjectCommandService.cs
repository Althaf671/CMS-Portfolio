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

internal sealed class PortfolioProjectCommandService : IPortfolioProjectCommandService
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IStorageService _storageService;

    public PortfolioProjectCommandService(
        IApplicationDbContext dbContext,
        IStorageService storageService,
        IAuditLogger auditLogger)
    {
        _dbContext = dbContext;
        _storageService = storageService;
    }

    public async Task<Result> CreateAsync(
        CreatePortfolioProjectRequest request,
        CancellationToken cancellationToken)
    {
        var formErrors = new List<Error>();

        request.Title = request.Title.Trim().ToPascalCaseWithSpaces();
        request.Slug = request.Slug.Trim().ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        request.CaseStudy = string.IsNullOrWhiteSpace(request.CaseStudy)
            ? null
            : RichTextHelper.SanitizeJson(request.CaseStudy);

        request.KeyFeatures = string.IsNullOrWhiteSpace(request.KeyFeatures)
            ? null
            : RichTextHelper.SanitizeJson(request.KeyFeatures);

        var categoryExisted = await _dbContext.PortfolioCategories
            .AnyAsync(x => x.Id == request.PortfolioCategoryId, cancellationToken);
        if (!categoryExisted)
            formErrors.Add(PortfolioProjectError.SelectedCategoryDoesNotExist);

        var nameDuplicated = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.Title == request.Title, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(PortfolioProjectError.NameDuplicated);

        var slugDuplicated = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.Slug == request.Slug, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(PortfolioProjectError.SlugDuplicated);

        var dsplyOrdrConflicted = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder, cancellationToken);
        if (dsplyOrdrConflicted)
            formErrors.Add(PortfolioProjectError.DisplayOrderConflicted);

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

        var item = PortfolioProject.Create(
            title: request.Title,
            slug: request.Slug,
            tagline: request.Tagline,
            clientName: request.ClientName,
            role: request.Role,
            techStack: request.TechStack,
            liveOrRepoUrl: ParseUri(request.LiveOrRepoUrl),
            startedAt: request.StartedAt,
            completedAt: request.CompletedAt,
            isFeatured: request.IsFeatured,
            metaTitle: request.MetaTitle,
            metaDescription: request.MetaDescription,
            description: request.Description,
            status: request.Status,
            caseStudy: request.CaseStudy,
            keyFeatures: request.KeyFeatures,
            videoDemoUrl: ParseUri(request.VideoDemoUrl),
            image: imgMetadata.Value!,
            displayOrder: request.DisplayOrder,
            portfolioCategoryId: request.PortfolioCategoryId);

        if (item.IsFailure)
            return Result.Failure(item.Error);

        _dbContext.PortfolioProjects.Add(item.Value!);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    public async Task<Result> EditAsync(
        string id,
        EditPortfolioProjectRequest request,
        CancellationToken cancellationToken)
    {
        var existingItem = await _dbContext.PortfolioProjects
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingItem is null)
            return Result.Failure(PortfolioProjectError.NotFound);

        var formErrors = new List<Error>();

        request.Title = request.Title.ToPascalCaseWithSpaces();
        request.Slug = request.Slug.ToSlug();
        request.Description = RichTextHelper.SanitizeJson(request.Description);

        request.CaseStudy = string.IsNullOrWhiteSpace(request.CaseStudy)
            ? null
            : RichTextHelper.SanitizeJson(request.CaseStudy);

        request.KeyFeatures = string.IsNullOrWhiteSpace(request.KeyFeatures)
            ? null
            : RichTextHelper.SanitizeJson(request.KeyFeatures);

        if (!string.IsNullOrWhiteSpace(request.PortfolioCategoryId))
        {
            var categoryExisted = await _dbContext.PortfolioCategories
                .AnyAsync(x => x.Id == request.PortfolioCategoryId, cancellationToken);
            if (!categoryExisted)
                formErrors.Add(PortfolioProjectError.SelectedCategoryDoesNotExist);
        }

        var nameDuplicated = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.Title == request.Title && x.Id != id, cancellationToken);
        if (nameDuplicated)
            formErrors.Add(PortfolioProjectError.NameDuplicated);

        var slugDuplicated = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.Slug == request.Slug && x.Id != id, cancellationToken);
        if (slugDuplicated)
            formErrors.Add(PortfolioProjectError.SlugDuplicated);

        var dsplyOrdrConflicted = await _dbContext.PortfolioProjects
            .AnyAsync(x => x.DisplayOrder == request.DisplayOrder && x.Id != id, cancellationToken);
        if (dsplyOrdrConflicted)
            formErrors.Add(PortfolioProjectError.DisplayOrderConflicted);

        if (formErrors.Count > 0)
            return Result.Failure(formErrors);

        var result = existingItem.ChangeTitle(request.Title)
            .Bind(() => existingItem.ChangeSlug(request.Slug))
            .Bind(() => existingItem.UpdateTagline(request.Tagline))
            .Bind(() => existingItem.UpdateClientName(request.ClientName))
            .Bind(() => existingItem.UpdateRole(request.Role))
            .Bind(() => existingItem.UpdateTechStack(request.TechStack))
            .Bind(() => existingItem.ChangeLiveOrRepoUrl(ParseUri(request.LiveOrRepoUrl)))
            .Bind(() => existingItem.UpdateTimeline(request.StartedAt, request.CompletedAt))
            .Bind(() => existingItem.UpdateMetaTitle(request.MetaTitle))
            .Bind(() => existingItem.UpdateMetaDescription(request.Description))
            .Bind(() => existingItem.ChangeStatus(request.Status))
            .Bind(() => existingItem.UpdateCaseStudy(request.CaseStudy))
            .Bind(() => existingItem.UpdateKeyFeatures(request.KeyFeatures))
            .Bind(() => existingItem.ChangeVideoDemoUrl(ParseUri(request.VideoDemoUrl)))
            .Bind(() => existingItem.Reorder(request.DisplayOrder))
            .BindIf(request.IsFeatured is true, existingItem.MarkAsFeatured)
            .BindIf(request.IsFeatured is false, existingItem.UnmarkAsFeatured)
            .BindIf(request.IsPublished is true, existingItem.Publish)
            .BindIf(request.IsPublished is false, existingItem.Unpublish);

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

            result = result.Bind(() => existingItem.ChangeCoverImage(imgMetadata.Value!));
            if (result.IsFailure)
                return result;
        }

        if (!string.IsNullOrWhiteSpace(request.PortfolioCategoryId))
        {
            result = result.Bind(() => existingItem.MoveToCategory(request.PortfolioCategoryId));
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
        var existingItem = await _dbContext.PortfolioProjects
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
        if (existingItem is null)
            return Result.Failure(PortfolioProjectError.NotFound);

        var deleted = existingItem.Delete();
        if (deleted.IsIdempotent)
            return Result.Idempotance;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }

    private static List<string> ParseTechStack(string? input)
        => string.IsNullOrWhiteSpace(input)
            ? []
            : input.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

    private static Uri? ParseUri(string? url)
        => string.IsNullOrWhiteSpace(url)
            ? null
            : new Uri(url.Trim());
}
