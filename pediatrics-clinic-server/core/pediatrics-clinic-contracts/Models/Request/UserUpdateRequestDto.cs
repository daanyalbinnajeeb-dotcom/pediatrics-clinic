namespace pediatrics_clinic_contracts.Models.Request
{
    public class UserUpdateRequestDto
    {
        required public string FirstName { get; set; }

        required public string LastName { get; set; }

        required public string Email { get; set; }

        public string? Specialty { get; set; }
    }
}