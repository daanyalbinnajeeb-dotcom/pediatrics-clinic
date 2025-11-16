using pediatrics_clinic_contracts.Models.Response;

namespace pediatrics_clinic_contracts.Models.Request
{
    public class AvailabilityRequest
    {
        required public AvailabilityDto Availability { get; set; }
        required public string UserId { get; set; }
    }
}