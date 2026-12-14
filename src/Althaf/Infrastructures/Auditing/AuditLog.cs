/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.Net;

namespace Althaf.Web.Infrastructures.Auditing;

internal sealed class AuditLog
{
    public string Id { get; init; } = Ulid.NewUlid().ToString();
    public string ActorUserId { get; init; } = string.Empty;
    public string Action { get; init; } = string.Empty;
    public string EntityType { get; init; } = string.Empty;
    public string? EntityId { get; init; }
    public string? Description { get; init; }
    public string? PreviousValues { get; init; }
    public string? NewValues { get; init; }
    public IPAddress? IpAddress { get; init; }
    public DateTimeOffset OccurredOn { get; init; } = DateTimeOffset.UtcNow;

    public static AuditLog Create(
        string actorUserId,
        string action,
        string entityType,
        string? entityId = null,
        string? description = null,
        IPAddress? ipAddress = null,
        string? previousValues = null,
        string? newValues = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(entityType);

        return new AuditLog
        {
            ActorUserId = actorUserId.Trim(),
            Action = action.Trim(),
            EntityType = entityType.Trim(),
            EntityId = entityId,
            Description = description?.Trim(),
            PreviousValues = previousValues,
            NewValues = newValues,
            IpAddress = ipAddress,
        };
    }
}