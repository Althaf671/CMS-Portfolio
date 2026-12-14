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

namespace Althaf.Web.SharedKernel.Abstractions;

internal abstract class ExceptionBase : Exception
{
    public abstract ErrorType ErrorType { get; }
    public abstract string Domain { get; }

    protected ExceptionBase(string message) : base(message) { }
}