namespace pediatrics_clinic_api
{
    using pediatrics_clinic_api.Registers;

    public class Program
    {
        public static void Main(string[] args)
        {
            ILogger<Program> logger = LoggerFactory.Create(config => { config.AddConsole(); }).CreateLogger<Program>();

            try
            {
                RunApplication(BuildApplication(WebApplication.CreateBuilder(args)));
            }
            catch (Exception ex)
            {
                logger.LogInformation(ex, "Host terminated unexpectedly");
            }
        }
        private static WebApplication BuildApplication(WebApplicationBuilder builder)
        {
            builder.Services
            .AddCors(options =>
                {
                    options.AddPolicy("AllowAll", policy =>
                    {
                        policy.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                    });
                })
                .RegisterLogger()
                .RegisterSettings()
                .RegisterDatabase()
                .AddSingleton(builder.Environment)
                .AddSwaggerGen()
                .RegisterHealthChecks(builder.Configuration)
                .RegisterServices()
                .RegisterControllers();

            return builder.Build();
        }

        private static void RunApplication(WebApplication app)
        {
            app
            .UseCors("AllowAll")
                .UseRouting()
                .UseSwagger()
                .UseSwaggerUI()
                .UseHealthCheck()
                .UseAuthentication()
                .UseAuthorization()
                .UseCustomEndpoints();

            app.Run();
        }
    }
}
