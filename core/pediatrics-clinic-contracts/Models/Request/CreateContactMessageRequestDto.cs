namespace pediatrics_clinic_contracts.Models.Request
{
    public class CreateContactMessageRequestDto
    {
        required public string Name { get; set; }

        required public string Email { get; set; }

        public string? Subject { get; set; }

        required public string Message { get; set; }

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                return Result.BadRequest<bool>("Name is required.");
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                return Result.BadRequest<bool>("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(Message))
            {
                return Result.BadRequest<bool>("Message is required.");
            }

            return Result.Success(true);
        }
    }
}