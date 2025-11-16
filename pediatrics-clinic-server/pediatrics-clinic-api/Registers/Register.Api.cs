namespace pediatrics_clinic_api.Registers
{
    public static partial class Register
    {
        public static IApplicationBuilder UseCustomEndpoints(this IApplicationBuilder app)
        {
            app.UseEndpoints(configure =>
            {
                configure.MapControllers();
            });

            return app;
        }
    }
}