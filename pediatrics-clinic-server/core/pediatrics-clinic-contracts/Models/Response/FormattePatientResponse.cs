namespace pediatrics_clinic_contracts.Models.Response
{
    public class FormattePatientResponse
    {
        required public string Id { get; set; }

        public string FirstName { get; set; } = "Unknown";

        public string LastName { get; set; } = "Patient";

        public string Email { get; set; } = "No email provided";

        public string Phone { get; set; } = "No phone provided";

        public string DateOfBirth { get; set; } = "Not provided";
    }
}