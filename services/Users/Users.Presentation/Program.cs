using Serilog;
using Serilog.Formatting.Compact;
using Users.Application;
using Users.Infrastructure;
using Users.Presentation.Extensions;
using Users.Presentation.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .WriteTo.Console(new CompactJsonFormatter()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddOpenTelemetryConfiguration(builder.Configuration);

builder.Services.AddUsersApplicationServices();
builder.Services.AddUsersInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.MapPrometheusScrapingEndpoint();

try
{
    app.Services.ApplyMigrations();
}
catch (Exception ex)
{
    app.Logger.LogWarning(ex, "Could not apply migrations on startup");
}

app.Run();

public partial class Program;
