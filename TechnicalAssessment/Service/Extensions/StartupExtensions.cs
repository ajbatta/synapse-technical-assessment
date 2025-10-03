using Polly;
using Polly.Extensions.Http;
using TechnicalAssessment.Features.PhysicianNoteParser;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;
using TechnicalAssessment.Features.PhysicianNoteParser.Services;
using TechnicalAssessment.FileSystem.Services;
using TechnicalAssessment.Service.Constants;
using TechnicalAssessment.Service.Settings;

namespace TechnicalAssessment.Service.Extensions
{
    internal static class StartupExtensions
    {
        internal static void AddHttpClients(this IServiceCollection services, IConfiguration configuration)
        {
            ServiceConfiguration serviceConfiguration = configuration.GetSection(nameof(ServiceConfiguration)).Get<ServiceConfiguration>() ?? new();

            var retryPolicy = HttpPolicyExtensions.HandleTransientHttpError() // HttpRequestException, 5XX and 408  
                .Or<TaskCanceledException>()
                .Or<TimeoutException>()
                .WaitAndRetryAsync(serviceConfiguration.HttpRetryCount, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
            var timeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(serviceConfiguration.HttpTimeout);
            var combinedPolicy = Policy.WrapAsync(retryPolicy, timeoutPolicy);

            services.ConfigureHttpClientDefaults(builder =>
            {
                builder.AddPolicyHandler(combinedPolicy);
            });

            services.AddHttpClient(ServiceConstants.AlertApiHttpClientName, client =>
            {
                client.BaseAddress = serviceConfiguration?.AlertApiBaseUrl;
            });
        }

        internal static void AddServices(this IServiceCollection services)
        {
            services.AddSingleton<INoteParser, CommonParser>();
            services.AddSingleton<INoteParser, CpapParser>();
            services.AddSingleton<INoteParser, OxygenParser>();
            services.AddSingleton<IParserMediator, ParserMediator>();

            services.AddTransient<IAlertApiService, AlertApiService>();
            services.AddSingleton<IFileService, FileService>();
        }
    }
}
