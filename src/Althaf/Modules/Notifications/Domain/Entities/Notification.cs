/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Modules.Notifications.Common.Enums;
using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.Modules.Notifications.Domain.Entities;

/// <summary>
/// <para>Merepresentasikan notifikasi in-app untuk seorang pengguna (berbasis AppUserId).</para>
///
/// Setiap notifikasi dimulai dengan status <see cref="NotificationStatus.Unread"/> dan hanya
/// dapat ditandai sebagai telah dibaca melalui <see cref="MarkAsRead"/>.
/// </summary>
internal sealed class Notification
{
    /// <summary>Id unik notifikasi.</summary>
    public string Id { get; private set; } = string.Empty!;

    /// <summary>Judul singkat notifikasi.</summary>
    public string Title { get; private set; } = string.Empty!;

    /// <summary>Isi pesan notifikasi.</summary>
    public string Content { get; private set; } = string.Empty!;

    /// <summary>Jenis atau tingkat notifikasi.</summary>
    public NotificationType Type { get; private set; }

    /// <summary>Status baca notifikasi saat ini.</summary>
    public NotificationStatus Status { get; private set; }

    /// <summary>URL tujuan saat notifikasi diklik, kosong jika tidak ada aksi navigasi.</summary>
    public string? ActionUrl { get; private set; }

    /// <summary>Waktu notifikasi dibuat (UTC).</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Id pengguna penerima notifikasi.</summary>
    public string AppUserId { get; private set; } = string.Empty!;

    private Notification() { }

    private Notification(
        string id,
        string title,
        string content,
        NotificationType type,
        string? actionUrl,
        DateTimeOffset createdAt,
        string appUserId)
    {
        Id = id;
        Title = title;
        Content = content;
        Type = type;
        Status = NotificationStatus.Unread;
        ActionUrl = actionUrl;
        CreatedAt = createdAt;
        AppUserId = appUserId;
    }

    public static Result<Notification> Create(
        string title,
        string content,
        NotificationType type,
        string? actionUrl,
        string appUserId)
    {
        var validation = Validate();
        if (validation.IsFailure)
            return Result<Notification>.Failure(validation.Error);

        return Result<Notification>.Success(
            new Notification(
                id: Ulid.NewUlid().ToString(),
                title: title.Trim(),
                content: content.Trim(),
                type: type,
                actionUrl: actionUrl?.Trim(),
                createdAt: DateTimeOffset.UtcNow,
                appUserId: appUserId));
    }

    public Result MarkAsRead()
    {
        if (Status == NotificationStatus.Read)
            return Result.Success;

        Status = NotificationStatus.Read;

        return Result.Success;
    }

    private static Result Validate()
    {
        // Tidak ada logika bisnis.
        return Result.Success;
    }
}
