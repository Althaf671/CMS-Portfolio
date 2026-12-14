/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Interfaces;

public interface IAuditLogger
{
    public void Log(
        string action,
        string entityType,
        string? entityId = null,
        string? description = null);
}