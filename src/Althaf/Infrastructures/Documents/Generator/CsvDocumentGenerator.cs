/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Storages;

namespace Althaf.Web.Infrastructures.Documents.Generator;

internal sealed class CsvDocumentGenerator : IDocumentGenerator<CsvDocumentGenerator>
{
    public Task<GeneratedDocumentResponse> GenerateAsync(
        CsvDocumentGenerator request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}