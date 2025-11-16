namespace pediatrics_clinic_services.Interfaces
{
    public interface IJwtService
    {
        string GenerateJwtToken(string userId, string role);
    }
}