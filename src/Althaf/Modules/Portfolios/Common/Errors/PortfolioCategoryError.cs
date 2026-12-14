/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Portfolios.Domain.Entities;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.Errors;

namespace Althaf.Web.Modules.Portfolios.Common.Errors;

internal static class PortfolioCategoryError
{
    private const string Domain = nameof(PortfolioCategory);

    public static readonly Error NotFound =
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.NotFound",
            "Kategori tidak ditemukan.",
            Domain);

    public static readonly Error DisplayOrderShouldAboveZero =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.DisplayOrderShouldAboveZero",
            "Urutan pada etalase minimal 1.",
            Domain) with
        {
            Field = "DisplayOrder"
        };

    public static readonly Error DisplayOrderConflicted =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.DisplayOrderConflicted",
            "Urutan tampil ini sudah digunakan oleh kategori lain.",
            Domain) with
        {
            Field = "DisplayOrder"
        };

    public static readonly Error NameDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.NameDuplicated",
            "Nama ini sudah digunakan oleh kategori lain.",
            Domain) with
        {
            Field = "Name"
        };

    public static readonly Error SlugDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.SlugDuplicated",
            "Slug ini sudah digunakan oleh kategori lain.",
            Domain) with
        {
            Field = "Slug"
        };

    public static readonly Error CantDeleteCurrentlyInUse =
        Error.Create(
            ErrorType.Conflict,
            $"{Domain}.CantDeleteCurrentlyInUse",
            "Kategori tidak bisa dihapus karena ada item yang menggunakan kategori ini.",
            Domain);
}