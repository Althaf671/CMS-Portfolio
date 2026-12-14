/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.Modules.Visitors.Domain.Entities;

internal sealed class Visitor
{
    public string Id { get; set; } = string.Empty;
    public DateTimeOffset FirstVisitedAt { get; set; }
    public DateTimeOffset LastVisitedAt { get; set; }

    public Visitor() { }

    public Visitor(
        string id,
        DateTimeOffset firstVisitedAt,
        DateTimeOffset lastVisitedAt)
    {
        Id = id;
        FirstVisitedAt = firstVisitedAt;
        LastVisitedAt = lastVisitedAt;
    }
}