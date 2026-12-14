/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using System.ComponentModel.DataAnnotations;
using Althaf.Web.Modules.Notifications.Common.Enums;

namespace Althaf.Web.Modules.Notifications.Models;

public sealed record NotificationDetailResponse
{
    [Display(Name = "ID Notifikasi")]
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Judul")]
    public string Title { get; init; } = string.Empty;

    [Display(Name = "Isi Pesan")]
    public string Content { get; init; } = string.Empty;

    [Display(Name = "Tipe Notifikasi")]
    public NotificationType Type { get; init; }

    [Display(Name = "Status Baca")]
    public NotificationStatus Status { get; init; }

    [Display(Name = "Dibuat Pada")]
    public DateTimeOffset CreatedAt { get; init; }

    [Display(Name = "ID Pengguna")]
    public string AppUserId { get; init; } = string.Empty;

    public override string ToString()
        => $"""
        [Notification Detail Response]
        Id: {Id}
        Title: {Title}
        Content: {Content}
        Type: {Type}
        Status: {Status}
        Created At: {CreatedAt:O}
        App User Id: {AppUserId}
        """;
}

public sealed record NotificationLookupResponse
{
    public string Id { get; init; } = string.Empty;

    [Display(Name = "Judul")]
    public string Title { get; init; } = string.Empty;

    [Display(Name = "Tipe")]
    public NotificationType Type { get; init; }

    [Display(Name = "Status")]
    public NotificationStatus Status { get; init; }

    public string? ActionUrl { get; init; }

    [Display(Name = "Waktu")]
    public DateTimeOffset CreatedAt { get; init; }

    public override string ToString()
        => $"""
        [Notification Lookup Response]
        Id: {Id}
        Title: {Title}
        Type: {Type}
        Status: {Status}
        Action Url: {ActionUrl ?? "-"}
        Created At: {CreatedAt:O}
        """;
}

public sealed record class NotificationListResponse
{
    public IReadOnlyList<NotificationLookupResponse> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    public int TotalPages =>
        PageSize > 0
            ? (int)Math.Ceiling((double)TotalCount / PageSize)
            : 0;
}