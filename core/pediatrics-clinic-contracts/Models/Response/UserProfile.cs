namespace pediatrics_clinic_contracts.Models.Response
{
    public class UserProfile : UserResponse
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Specialty { get; set; } = null;
    }
}