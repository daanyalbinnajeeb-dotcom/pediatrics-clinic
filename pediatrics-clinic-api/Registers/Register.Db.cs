namespace pediatrics_clinic_api.Registers
{
    using MongoDB.Driver;
    using pediatrics_clinic_contracts.Interfaces;

    public static partial class Register
    {
        public static IServiceCollection RegisterDatabase(this IServiceCollection services)
        {
            services.AddSingleton<IMongoClient>(sp =>
           {
               var settings = sp.GetRequiredService<IMongoDbSettings>();
               return new MongoClient(settings.ConnectionURI);
           });

            return services;
        }
    }
}