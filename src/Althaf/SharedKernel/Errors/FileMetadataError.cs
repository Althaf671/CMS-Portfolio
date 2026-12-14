/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Constants;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.ValueObjects;

namespace Althaf.Web.SharedKernel.Errors;

internal static class FileMetadataError
{
    private const string Domain = nameof(FileMetadata);

    public static readonly Error PublicIdRequired =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.PublicIdRequired",
            "Public ID file tidak boleh kosong.",
            Domain);

    public static readonly Error PublicIdTooShort =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.PublicIdTooShort",
            $"Panjang karakter Public ID tidak boleh kurang dari {FileMetadataConstant.MinPublicIdLength} karakter.",
            Domain);

    public static readonly Error PublicIdTooLong =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.PublicIdTooLong",
            $"Panjang karakter Public ID tidak boleh lebih dari {FileMetadataConstant.MaxPublicIdLength} karakter.",
            Domain);

    public static readonly Error UrlRequired =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.UrlRequired",
            "URL publik file tidak boleh kosong.",
            Domain);

    public static readonly Error InvalidUrl =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.InvalidUrl",
            "URL publik file harus berupa URI absolut yang valid.",
            Domain);

    public static readonly Error UnauthorizedUrlDomain =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.UnauthorizedUrlDomain",
            "Domain URL publik file tidak diizinkan oleh sistem.",
            Domain);
}
