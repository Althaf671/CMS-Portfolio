/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Models.Documents;

namespace Althaf.Web.SharedKernel.Interfaces;

public interface IStorageService
{
    public Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        CancellationToken cancellationToken);

    public Task<Result<FileUploadResponse>> UploadAsync(
        IFormFile file,
        string directory,
        IEnumerable<string> allowedMimeTypes,
        CancellationToken cancellationToken);

    public Task<Result> DeleteAsync(
        string publicId,
        CancellationToken cancellationToken);
}