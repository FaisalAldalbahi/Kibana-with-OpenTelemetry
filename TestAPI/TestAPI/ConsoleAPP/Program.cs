using ConsoleAPP.Middleware;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Sinks.OpenTelemetry;
using Serilog.Events;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Serilog: Console + OpenTelemetry sink (OTLP → Collector) for console logs
Log.Logger = new LoggerConfiguration()
    .Enrich.WithProperty("service.name", "TestAPI")
    .Enrich.WithProperty("environment.name", builder.Environment.EnvironmentName)
    .Enrich.FromLogContext()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.OpenTelemetry(options =>
    {
        options.Endpoint = "http://localhost:4317";
        options.Protocol = OtlpProtocol.Grpc;
        options.ResourceAttributes["service.name"] = "TestAPI";
        options.ResourceAttributes["environment.name"] = builder.Environment.EnvironmentName;
    })
    .CreateLogger();

builder.Host.UseSerilog();

// Tracing: ASP.NET Core + HttpClient → OTLP
builder.Services.AddOpenTelemetry()
    .ConfigureResource(rb => rb
        .AddService("TestAPI"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(o =>
        {
            o.RecordException = true;
        })
        .AddHttpClientInstrumentation()
        .AddOtlpExporter(opts =>
        {
            opts.Endpoint = new Uri("http://localhost:4317"); //collector endpoint
        }));

// Add services
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

Log.Information("TestAPI starting up");

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

Log.Information("TestAPI ready to accept requests");

app.Run();
