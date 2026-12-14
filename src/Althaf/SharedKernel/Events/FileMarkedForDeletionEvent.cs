/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Abstractions;

namespace Althaf.Web.SharedKernel.Events;

internal sealed record FileMarkedForDeletionEvent(string PublicId) : DomainEvent;