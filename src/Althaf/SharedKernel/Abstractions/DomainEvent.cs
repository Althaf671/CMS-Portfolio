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

namespace Althaf.Web.SharedKernel.Abstractions;

internal abstract record DomainEvent : IDomainEvent
{
    public string Id { get; init; } = Ulid.NewUlid().ToString();
    public DateTimeOffset OccuredAt { get; init; } = DateTimeOffset.UtcNow;
}