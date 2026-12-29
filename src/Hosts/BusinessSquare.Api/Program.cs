using BusinessSquare.Api.Controllers;
using BusinessSquare.Api.Middleware;
using BusinessSquare.Api.Setup;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Api;
using BusinessSquare.Modules.Inventory.Api;
using BusinessSquare.Modules.Leasing.Api;
using BusinessSquare.Modules.Organizations.Api;
using BusinessSquare.Modules.Ownership.Api;
using BusinessSquare.Modules.Properties.Api;
using BusinessSquare.Modules.Tenancy.Api;

var builder = WebApplication.CreateBuilder(args);

// Local secrets, never committed. Environment variables still win.
builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.local.json", optional: true);
builder.Configuration.AddEnvironmentVariables();

if (!builder.Environment.IsDevelopment())
    builder.Logging.ClearProviders().AddJsonConsole(options => options.IncludeScopes = true);

builder.Services.AddBuildingBlocks();
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddOrganizationsModule();
builder.Services.AddTenancyModule();
builder.Services.AddPropertyModule();
builder.Services.AddInventoryModule();
builder.Services.AddOwnershipModule();
builder.Services.AddLeasingModule(builder.Configuration, builder.Environment);
builder.Services.AddScoped<OrganizationScopeResolver>();
builder.Services.AddMediatR(options => options.RegisterServicesFromAssemblyContaining<DashboardController>());
builder.Services.AddErrorHandling().AddLocalizedValidation();
builder.Services.AddApiJson().AddMalformedRequestResponses().AddApiLocalization().AddRequestLimits().AddTrustedProxies(builder.Configuration);
builder.Services.AddApiDescription();
builder.Services.AddHealthChecks().AddNpgSql(provider => provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")!);

var app = builder.Build();

app.UseForwardedHeaders();
app.UseRequestLocalization();
app.UseMiddleware<ErrorHandlingMiddleware>();
if (!app.Environment.IsDevelopment()) app.UseHsts();
// Before authorization, which would otherwise refuse the page's own files.
if (app.Environment.IsDevelopment())
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Business Square API v1");
        options.EnablePersistAuthorization();
    });
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<AccessScopeMiddleware>();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health/live", new() { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready").AllowAnonymous();
if (app.Environment.IsDevelopment()) app.MapOpenApi().AllowAnonymous();

await app.InitializeDatabaseAsync();
await app.RunAsync();

public partial class Program;
