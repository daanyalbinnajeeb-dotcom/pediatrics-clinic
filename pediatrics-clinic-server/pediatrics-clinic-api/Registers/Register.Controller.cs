namespace pediatrics_clinic_api.Registers
{
    using Microsoft.AspNetCore.Mvc;

    public static partial class Register
    {
        public static IServiceCollection RegisterControllers(this IServiceCollection services)
        {
            services
                .AddControllers();

            services.Configure<ApiBehaviorOptions>(x =>
            {
                x.SuppressModelStateInvalidFilter = true;
            });

            return services;
        }
    }
}