using Microsoft.AspNetCore.Builder;
using Serilog;
using Serilog.Exceptions;
using Serilog.Sinks.OpenTelemetry;
using System.Reflection;
using TechnicalAssessment.Logging.Constants;

namespace TechnicalAssessment.Logging.Extensions
{
    internal static class SerilogExtensions
    {
        internal static void ConfigureLogging(this IHostApplicationBuilder builder)
        {
            builder.Services.AddSerilog((loggerConfiguration) => loggerConfiguration
                .ConfigureAndEnrichLogger(builder.Configuration)
                .ConfigureOpenTelemetrySink(builder.Configuration));
        }

        internal static IHostBuilder ConfigureLogging(this IHostBuilder hostBuilder)
        {
            hostBuilder.UseSerilog((context, loggerConfiguration) => loggerConfiguration
                .ConfigureAndEnrichLogger(context.Configuration)
                .ConfigureOpenTelemetrySink(context.Configuration));
            return hostBuilder;
        }

        private static LoggerConfiguration ConfigureAndEnrichLogger(this LoggerConfiguration loggerConfiguration, IConfiguration configuration)
        {
            return loggerConfiguration
                .ReadFrom.Configuration(configuration)
                .Enrich.FromLogContext()
                .Enrich.WithAssemblyName()
                .Enrich.WithExceptionDetails()
                .Enrich.WithDemystifiedStackTraces()
                .Enrich.WithCorrelationIdHeader()
                .WriteTo.Console(outputTemplate: "{Timestamp:yyyy:MM:dd-HH:mm:ss}: {Level:u3}: {SourceContext}.{Method}: {CorrelationId}: {Message:lj}{NewLine}{Exception}")
                .MinimumLevel.Override("Azure", Serilog.Events.LogEventLevel.Warning);
        }

        private static LoggerConfiguration ConfigureOpenTelemetrySink(this LoggerConfiguration loggerConfiguration, IConfiguration configuration)
        {
            string url = configuration.GetValue(LoggingConstants.OpenTelemetryUrlEnvName, string.Empty)!;
            string protocol = configuration.GetValue(LoggingConstants.OpenTelemetryProtocolEnvName, string.Empty)!;
            string serviceName = configuration.GetValue(Assembly.GetExecutingAssembly().GetName().Name!, string.Empty)!;

            if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(serviceName) && Enum.TryParse(protocol, true, out OtlpProtocol otlpProtocol))
            {
                loggerConfiguration.WriteTo.OpenTelemetry(options =>
                {
                    options.Endpoint = url;
                    options.Protocol = otlpProtocol;
                    options.ResourceAttributes["service.instance.id"] = Environment.MachineName;
                });
            }

            return loggerConfiguration;
        }
    }
}
