/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Models.Documents;

public sealed record class FileUploadResponse
{
    public string Url { get; init; } = string.Empty;
    public string PublicId { get; init; } = string.Empty;
}