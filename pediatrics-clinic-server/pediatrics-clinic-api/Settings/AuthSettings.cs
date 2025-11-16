namespace pediatrics_clinic_api.Settings
{
    using pediatrics_clinic_contracts.Interfaces;

    public class AuthSettings(IConfiguration _configuration) : IAuthSettings
    {
        public string Issuer => _configuration.GetValue<string>("Jwt:Issuer")!;

        public string Audience => _configuration.GetValue<string>("Jwt:Audience")!;

        public string SecretKey => _configuration.GetValue<string>("Jwt:SecretKey")!;
    }
}