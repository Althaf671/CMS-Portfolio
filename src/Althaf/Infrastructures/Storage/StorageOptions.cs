/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace Althaf.Web.Infrastructures.Storage;

internal sealed class StorageOptions
{
    public const string SectionName = "Storage";

    [ValidateObjectMembers]
    public CloudinarySettings Cloudinary { get; set; } = new();

    [ValidateObjectMembers]
    public RetentionSettings Retention { get; set; } = new();

    public sealed class CloudinarySettings
    {
        [Required(ErrorMessage = "Storage:Cloudinary:CloudName wajib diisi.")]
        public string CloudName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Storage:Cloudinary:ApiKey wajib diisi.")]
        public string ApiKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "Storage:Cloudinary:ApiSecret wajib diisi.")]
        public string ApiSecret { get; set; } = string.Empty;
    }

    public sealed class RetentionSettings
    {
        [Range(0, 365, ErrorMessage = "Storage:Retention:RetentionDays harus antara 0 sampai 365 hari.")]
        public int RetentionDays { get; set; } = 7;

        [Range(1, 1440, ErrorMessage = "Storage:Retention:WorkerIntervalMinutes harus antara 1 sampai 1440 menit.")]
        public int WorkerIntervalMinutes { get; set; } = 60;

        [Range(1, 20, ErrorMessage = "Storage:Retention:MaxRetryCount harus antara 1 sampai 20.")]
        public int MaxRetryCount { get; set; } = 5;

        [Range(1, 500, ErrorMessage = "Storage:Retention:BatchSize harus antara 1 sampai 500.")]
        public int BatchSize { get; set; } = 50;
    }
}
