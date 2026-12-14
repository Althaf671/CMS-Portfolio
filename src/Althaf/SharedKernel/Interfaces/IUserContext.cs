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

namespace Althaf.Web.SharedKernel.Interfaces;

public interface IUserContext
{
    public string? UserId { get; }
    public string? Username { get; }
    public bool IsAuthenticated { get; }
    public IPAddress? IpAddress { get; }
    public IEnumerable<string> Roles { get; }
    public bool IsInRole(string role);
}