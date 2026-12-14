/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using Althaf.Web.Infrastructures.Storage.Handlers;
using Althaf.Web.Infrastructures.Storage.Services;
using Althaf.Web.Infrastructures.Storage.Workers;
using Althaf.Web.SharedKernel.Events;
using Althaf.Web.SharedKernel.Interfaces;
using CloudinaryDotNet;
using Microsoft.Extensions.Options;
using static Althaf.Web.Infrastructures.Storage.StorageOptions;

namespace Althaf.Web.Infrastructures.Storage;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Options binding and validation
        services.AddOptions<StorageOptions>()
            .Bind(configuration.GetSection(StorageOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Options unwrapping
        services.AddSingleton(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<StorageOptions>>().Value);

        // Options mapping
        services.AddSingleton(serviceProvider =>
        {
            CloudinarySettings cloudinary = serviceProvider
                .GetRequiredService<IOptions<StorageOptions>>()
                .Value
                .Cloudinary;

            var account = new Account(
                cloud: cloudinary.CloudName,
                apiKey: cloudinary.ApiKey,
                apiSecret: cloudinary.ApiSecret);

            return new Cloudinary(account);
        });

        services.AddHostedService<FileRetentionWorker>();
        services.AddScoped<IDomainEventHandler<FileMarkedForDeletionEvent>, FileMarkedForDeletionHandler>();
        services.AddScoped<IStorageService, CloudinaryStorageService>();

        return services;
    }
}