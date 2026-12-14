/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Enums;

namespace Althaf.Web.Infrastructures.Persistance.Exceptions;

internal sealed class CheckConstraintViolationException : DbExceptionBase
{
    public CheckConstraintViolationException(string message) : base(message)
    {
    }

    public override ErrorType ErrorType => ErrorType.BadRequest;
}