namespace pediatrics_clinic_services.Interfaces
{
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;

    public interface IUserService
    {
        Task<Result<NewRegisterUserResponse>> CreateNewUserAsync(RegisterRequestDto registerRequestDto);
        Task<Result<NewRegisterUserResponse>> LoginUserAsync(LoginRequestDto requestDto);
        Task<Result<UserResponse>> GetUserByIdAndTokenAsync(string userId, string jwtToken);
        Task<Result<UserResponse>> GetUserById(string userId);
        Task<Result<List<ProviderResponse>>> GetProviders();
        Task<Result<List<ProviderResponse>>> GetUsers();
        Task<Result<List<AvailabilityDto>>> GetAvailabilityById(string id);
        Task<Result<UserProfile>> GetUserProfileById(string userId);
        Task<Result<AvailabilityRequest>> SetAvailability(AvailabilityRequest availability);
        Task<Result<BaseReponse>> DeleteUser(string id);
        Task<Result<UserProfile>> UpdateUserProfileAsync(UserUpdateRequestDto requestDto);
    }
}