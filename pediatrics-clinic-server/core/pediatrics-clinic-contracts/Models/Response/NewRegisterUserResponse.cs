namespace pediatrics_clinic_contracts.Models.Response
{
    public class NewRegisterUserResponse : BaseReponse
    {
        required public string Token { get; set; }
        required public UserResponse User { get; set; }
    }
}