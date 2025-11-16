namespace pediatrics_clinic_api.Registers
{
    using HealthChecks.UI.Client;
    using Microsoft.AspNetCore.Diagnostics.HealthChecks;
    using Microsoft.Extensions.Diagnostics.HealthChecks;
    using pediatrics_clinic_api.Settings;

    public static partial class Register
    {
        public static IServiceCollection RegisterHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            MongoDbSettings dbSettings = new(configuration);

            services
                    .AddHealthChecks()
                    .AddSelfCheck()
                    .AddMongoDbCheck(dbSettings.ConnectionURI, dbSettings.DatabaseName);

            return services;
        }

        public static IApplicationBuilder UseHealthCheck(this IApplicationBuilder appBuilder)
        {
            appBuilder.UseHealthChecks("/hc", new HealthCheckOptions()
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            })
               .UseHealthChecks("/liveness", new HealthCheckOptions
               {
                   Predicate = r => r.Name.Contains("self")
               });

            return appBuilder;
        }

        private static IHealthChecksBuilder AddSelfCheck(this IHealthChecksBuilder hcBuilder) =>
           hcBuilder.AddCheck("self", () => HealthCheckResult.Healthy());

        private static IHealthChecksBuilder AddMongoDbCheck(this IHealthChecksBuilder hcBuilder, string connectionURI, string dbName) =>
           hcBuilder.AddMongoDb(connectionURI, name: dbName, timeout: TimeSpan.FromSeconds(5));
    }
}