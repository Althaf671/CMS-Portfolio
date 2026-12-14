/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Constants;

internal static class FileMetadataConstant
{
    public const int MinPublicIdLength = 3;
    public const int MaxPublicIdLength = 255;

    public static readonly string[] AllowedDomains =
    [
        "res.cloudinary.com"
    ];
}
