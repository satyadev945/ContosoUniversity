using System;
using ContosoUniversity.DAL;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data.Entity.Infrastructure.Interception;

var builder = WebApplication.CreateBuilder(args);

// MVC controllers and Razor views (replaces System.Web.Mvc and AreaRegistration/RouteConfig/FilterConfig).
builder.Services.AddControllersWithViews();

// Application Insights (replaces the System.Web based ApplicationInsightsHttpModule).
// Like the old SDK without an instrumentation key, telemetry stays off until a connection string is configured.
if (!string.IsNullOrWhiteSpace(builder.Configuration["ApplicationInsights:ConnectionString"])
    || !string.IsNullOrWhiteSpace(builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    builder.Services.AddApplicationInsightsTelemetry();
}

// Entity Framework 6 context, one instance per request, disposed by the container.
// The connection string replaces the web.config LocalDb default connection factory.
var connectionString = builder.Configuration.GetConnectionString("SchoolContext")
    ?? throw new InvalidOperationException("Connection string 'SchoolContext' is not configured.");
builder.Services.AddScoped(_ => new SchoolContext(connectionString));

// Command interceptors that Global.asax Application_Start registered.
DbInterception.Add(new SchoolInterceptorTransientErrors());
DbInterception.Add(new SchoolInterceptorLogging());

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    // Replaces the global HandleErrorAttribute of FilterConfig.
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
