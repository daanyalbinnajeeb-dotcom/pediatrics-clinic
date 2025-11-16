namespace pediatrics_clinic_contracts.Models.Request
{
    public class RegisterPatientRequestDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string? Role { get; set; }
        public PersonalInfoDto PersonalInfo { get; set; }
        public MedicalHistoryDto MedicalHistory { get; set; }
        public InsuranceInfoDto InsuranceInfo { get; set; }
    }
    public class PersonalInfoDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
    }

    public class InsuranceInfoDto
    {
        public string Provider { get; set; }
        public string PolicyNumber { get; set; }
        public DateTime? ValidTill { get; set; }
    }

    public class MedicalHistoryDto
    {
        public List<string> Conditions { get; set; }
        public List<string> Medications { get; set; }
        public List<string> Allergies { get; set; }
    }
}