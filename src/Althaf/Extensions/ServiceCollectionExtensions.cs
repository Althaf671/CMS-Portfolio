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
using AspNetCoreHero.ToastNotification;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWebServices(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        // Razor Pages
        services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizeFolder("/Admin", AppPermissions.Dashboard.Read);
        });

        // Antiforgery
        services.AddAntiforgery(options =>
        {
            options.HeaderName = "X-CSRF-TOKEN";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.Name = environment.IsDevelopment()
                ? "DevAntiForgery"
                : "__AntiForgery";
            options.Cookie.SecurePolicy = environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
        });

        // Localization

        // CORS

        // Rate Limiting
        services.AddRateLimiting(configuration);

        // Reverse proxy
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = 1;

            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
            options.KnownIPNetworks.Add(new System.Net.IPNetwork(IPAddress.Parse("172.28.0.0"), 16));
        });

        // Notification
        services.AddNotyf(config =>
        {
            config.DurationInSeconds = 7;
            config.IsDismissable = true;
            config.Position = NotyfPosition.TopRight;
        });

        // Temp data cookie
        services.Configure<CookieTempDataProviderOptions>(options =>
        {
            options.Cookie.Name = environment.IsDevelopment()
                ? "DEV-TEMPDATA"
                : "TEMPDATA";
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        // Health check
        services.AddHealthChecks();

        return services;
    }
}