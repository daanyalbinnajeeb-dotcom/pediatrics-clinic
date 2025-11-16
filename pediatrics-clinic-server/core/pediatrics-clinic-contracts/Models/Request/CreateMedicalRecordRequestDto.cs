namespace pediatrics_clinic_contracts.Models.Request
{
    public class CreateMedicalRecordRequestDto
    {
        required public string PatientId { get; set; }

        required public DateTime Date { get; set; } = DateTime.UtcNow;

        public string? Details { get; set; }

        public string? Doctor { get; set; }

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(PatientId))
            {
                return Result.BadRequest<bool>("Patient ID is required.");
            }

            if (Date == default)
            {
                return Result.BadRequest<bool>("Valid date is required.");
            }

            return Result.Success(true);
        }
    }
}