/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Models.Storages;

namespace Althaf.Web.SharedKernel.Interfaces;

public interface IDocumentGenerator<in TRequest>
{
    public Task<GeneratedDocumentResponse> GenerateAsync(
        TRequest request,
        CancellationToken cancellationToken);
}
