/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.Configurations;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.Auditing;
using Althaf.Web.Infrastructures.Documents;
using Althaf.Web.Infrastructures.Identity;
using Althaf.Web.Infrastructures.Observability;
using Althaf.Web.Infrastructures.Outbox;
using Althaf.Web.Infrastructures.Persistance;
using Althaf.Web.Infrastructures.Storage;
using Althaf.Web.Modules.Offerings;
using Althaf.Web.Modules.Portfolios;
using Althaf.Web.Modules.Visitors;

//========== Begin Application Bootstrap ==========//
var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;
var environment = builder.Environment;

// Global options binding and validation
services.AddOptions<ApplicationOptions>()
    .Bind(configuration.GetSection(ApplicationOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

services.AddOptions<FeatureManagementOptions>()
    .Bind(configuration.GetSection(FeatureManagementOptions.SectionName));

// Framework service collection
services.AddWebServices(configuration, environment);

// Infrastructure service collection
services.AddPersistance(configuration);
services.AddStorage(configuration);
services.AddDocumentService(configuration);
services.AddObservability(configuration);
services.AddIdentityInfrastructure(configuration, environment);
services.AddAuditingInfrastructure();
services.AddOutboxInfrastructure(configuration);

// Modules service collection
services.AddOfferingsModule();
services.AddPortfoliosModule();
services.AddVisitorsModule();

//========== End Application Bootstrap ==========//

var app = builder.Build();

//========== Begin Request Pipeline ==========//
app.UseWebApplication();
app.MapWebEndpoints();

app.MapGet("/data.json", (IWebHostEnvironment env) =>
{
    var filePath = Path.Combine(env.ContentRootPath, "data.json");
    return File.Exists(filePath)
        ? Results.File(filePath, "application/json")
        : Results.NotFound();
}).AllowAnonymous();
//========== End Request Pipeline ==========//

await app.InitializeDevelopmentDataAsync();

app.Run();
