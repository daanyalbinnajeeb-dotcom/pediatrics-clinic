namespace pediatrics_clinic_contracts.Models.Response
{
    public class ProviderResponse
    {
        required public string Id { get; set; }

        required public string Email { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Specialty { get; set; }

        public List<AvailabilityDto>? Availability { get; set; }
    }

    public class AvailabilityDto
    {
        required public string Date { get; set; }

        required public List<string> Slots { get; set; } = new();
    }
}