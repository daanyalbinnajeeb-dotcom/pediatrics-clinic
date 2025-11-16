namespace pediatrics_clinic_api.Registers
{
    public static partial class Register
    {
        public static IServiceCollection RegisterLogger(this IServiceCollection services)
        {
            services.AddLogging(configure => configure.AddConsole());

            return services;
        }
    }
}