namespace pediatrics_clinic_contracts.Models.Response
{
    public class TaskResponseDto
    {
        required public string Id { get; set; }
        required public string Type { get; set; }
        required public string Patient { get; set; }
        required public string Priority { get; set; }
        required public string DueDate { get; set; } // Use string if formatted like "26/7/2025", otherwise use DateTime
    }
}