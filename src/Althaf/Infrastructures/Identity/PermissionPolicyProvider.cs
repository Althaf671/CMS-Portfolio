/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace Althaf.Web.Infrastructures.Identity;

internal sealed class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public readonly IOptions<AuthorizationOptions> _options;

    public PermissionPolicyProvider(
        IOptions<AuthorizationOptions> options) : base(options)
    {
        _options = options;
    }

    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        AuthorizationPolicy? policy = await base.GetPolicyAsync(policyName);
        if (policy is not null)
            return policy;

        return new AuthorizationPolicyBuilder()
            .AddRequirements(new PermissionRequirement(policyName))
            .Build();
    }
}