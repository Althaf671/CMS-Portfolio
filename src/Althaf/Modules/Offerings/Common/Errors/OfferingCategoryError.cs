

using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.Errors;

namespace Althaf.Web.Modules.Offerings.Common.Errors;

internal static class OfferingCategoryError
{
    private const string Domain = nameof(OfferingCategory);

    public static readonly Error NotFound =
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.NotFound",
            "Jasa developer tidak ditemukan.",
            Domain);

    public static readonly Error DisplayOrderShouldAboveZero =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.DisplayOrderShouldAboveZero",
            "Urutan pada etalase minimal 1.",
            Domain);

    public static readonly Error DisplayOrderConflicted =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.DisplayOrderConflicted",
            "Urutan tampil ini sudah digunakan oleh Jasa developer lain.",
            Domain) with
        {
            Field = "DisplayOrder"
        };

    public static readonly Error NameDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.NameDuplicated",
            "Tidak bisa menggunakan nama ini karena telah dipakai oleh Jasa developer lain.",
            Domain) with
        {
            Field = "Name"
        };

    public static readonly Error SlugDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.SlugDuplicated",
            "Tidak bisa menggunakan slug ini karena telah dipakai oleh Jasa developer lain.",
            Domain) with
        {
            Field = "Slug"
        };
}