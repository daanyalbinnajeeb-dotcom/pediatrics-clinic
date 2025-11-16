namespace pediatrics_clinic_api.Registers
{
    using pediatrics_clinic_api.Settings;
    using pediatrics_clinic_contracts.Interfaces;

    public static partial class Register
    {
        public static IServiceCollection RegisterSettings(this IServiceCollection services)
        {
            services.AddSingleton<IMongoDbSettings, MongoDbSettings>();
            services.AddSingleton<IAuthSettings, AuthSettings>();
            return services;
        }
    }
}