namespace TechnicalAssessment.Service.Settings
{
    internal class ServiceConfiguration
    {
        public int HttpRetryCount { get; init; } = 3;
        public int HttpTimeout { get; init; } = 5;

        public Uri AlertApiBaseUrl { get; init; } = new("https://alert-api.com");
    }
}
