namespace pediatrics_clinic_contracts.Models.Request
{
    public class RegisterRequestDto
    {
        required public string Email { get; set; }

        required public string Username { get; set; }

        required public string Password { get; set; }

        required public string Role { get; set; }

        public virtual Result<bool> Validate()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Role))
            {
                return Result.BadRequest<bool>("Email, Password, and Role are required.");
            }

            if (!Email.Contains("@"))
            {
                return Result.BadRequest<bool>("Invalid email format.");
            }

            return Result.Success(true);
        }
    }
}