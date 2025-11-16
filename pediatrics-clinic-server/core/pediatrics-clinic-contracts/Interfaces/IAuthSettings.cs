namespace pediatrics_clinic_contracts.Interfaces
{
    public interface IAuthSettings
    {
        public string Issuer { get; }
        public string Audience { get; }
        public string SecretKey { get; }
    }
}