

using Althaf.Web.Modules.Offerings.Domain.Entities;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.Errors;

namespace Althaf.Web.Modules.Offerings.Common.Errors;

internal static class OfferingServiceError
{
    private const string Domain = nameof(OfferingService);

    public static readonly Error NotFound =
        Error.Create(
            ErrorType.NotFound,
            $"{Domain}.NotFound",
            "Paket developer tidak ditemukan.",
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
            "Urutan tampil ini sudah digunakan oleh paket jasa lain.",
            Domain) with
        {
            Field = "DisplayOrder"
        };

    public static readonly Error MaxParticipantMustBePositive =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.MaxParticipantMustBePositive",
            "Jumlah maksimal peserta minimal 1.",
            Domain);

    public static readonly Error DurationMustBeAboveTenMinutes =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.DurationMustBeAboveTenMinutes",
            "Durasi minimal adalah 10 menit.",
            Domain);

    public static readonly Error NameDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.NameDuplicated",
            "Tidak bisa menggunakan nama ini karena telah dipakai oleh paket developer lain.",
            Domain) with
        {
            Field = "Name"
        };

    public static readonly Error SlugDuplicated =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.SlugDuplicated",
            "Tidak bisa menggunakan slug ini karena telah dipakai oleh paket developer lain.",
            Domain) with
        {
            Field = "Slug"
        };

    public static readonly Error SelectedServiceDoesNotExist =
        Error.Create(
            ErrorType.BadRequest,
            $"{Domain}.SelectedServiceDoesNotExist",
            "Kategori ini tidak ditemukan.",
            Domain) with
        {
            Field = "OfferingCategoryId"
        };
}