/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Middlewares;

namespace Althaf.Web.Extensions;

internal static class ApplicationBuilderExtensions
{
    public static WebApplication UseWebApplication(
        this WebApplication app)
    {
        // Reverse proxy
        app.UseForwardedHeaders();

        // Logging
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Exception handling & HSTS
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/Error/{0}");

        // HTTPS redirection
        app.UseHttpsRedirection();

        // Routing
        app.UseRouting();

        // Notifications
        app.UseNotyf();

        // Rate limiting
        app.UseRateLimiter();

        // Authentication
        app.UseAuthentication();

        // Authorization
        app.UseAuthorization();

        // Health check
        app.MapHealthChecks("/health");

        return app;
    }

    public static WebApplication MapWebEndpoints(
        this WebApplication app)
    {
        // Static assets
        app.MapStaticAssets();

        // Razor Pages
        app.MapRazorPages()
           .WithStaticAssets();

        return app;
    }
}