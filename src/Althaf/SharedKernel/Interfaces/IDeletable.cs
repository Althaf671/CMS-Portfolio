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

public interface IDeletable
{
    public bool IsDeleted { get; }
    public DateTimeOffset? DeletedAt { get; }
}