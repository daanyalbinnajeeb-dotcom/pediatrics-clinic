namespace pediatrics_clinic_contracts.Models.Request
{
    public class LoginRequestDto
    {
        required public string Email { get; set; }

        required public string Password { get; set; }

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                return Result.BadRequest<bool>("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                return Result.BadRequest<bool>("Password is required.");
            }

            return Result.Success(true);
        }
    }
}