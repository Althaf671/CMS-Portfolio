/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Microsoft.Extensions.Options;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Althaf.Web.Infrastructures.Observability;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddObservability(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Options binding and validation
        services.AddOptions<TelemetryOptions>()
            .Bind(configuration.GetSection(TelemetryOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options mapping
        services.AddOpenTelemetry();

        services.ConfigureOpenTelemetryTracerProvider((serviceProvider, tracing) =>
        {
            TelemetryOptions telemetry = serviceProvider
                .GetRequiredService<IOptions<TelemetryOptions>>()
                .Value;

            tracing.ConfigureResource(resource => resource.AddService(
                serviceName: telemetry.ServiceName,
                serviceVersion: telemetry.ServiceVersion));

            if (telemetry.EnableAspNetCoreInstrumentation)
                tracing.AddAspNetCoreInstrumentation();

            if (telemetry.EnableHttpClientInstrumentation)
                tracing.AddHttpClientInstrumentation();

            if (telemetry.EnableConsoleExporter)
                tracing.AddConsoleExporter();
        });

        return services;
    }
}