namespace pediatrics_clinic_contracts.Models.Response
{
    public class UserResponse
    {
        required public string Id { get; set; }
        required public string UserName { get; set; }
        required public string Email { get; set; }
        required public string Role { get; set; }
    }
}