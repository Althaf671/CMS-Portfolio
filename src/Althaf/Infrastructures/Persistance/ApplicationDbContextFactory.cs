/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Althaf.Web.Infrastructures.Persistance;

internal sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            var host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost";
            var port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";
            var db = Environment.GetEnvironmentVariable("POSTGRES_DB")
                ?? throw new InvalidOperationException("Environment variable 'ConnectionStrings__Default' atau 'POSTGRES_DB' belum di-set.");
            var user = Environment.GetEnvironmentVariable("POSTGRES_USER")
                ?? throw new InvalidOperationException("Environment variable 'POSTGRES_USER' belum di-set.");
            var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
                ?? throw new InvalidOperationException("Environment variable 'POSTGRES_PASSWORD' belum di-set.");

            connectionString = $"Host={host};Port={port};Database={db};Username={user};Password={password}";
        }

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new ApplicationDbContext(optionsBuilder.Options);
    }
}
