namespace pediatrics_clinic_api.Controllers
{
    using System.Security.Claims;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using pediatrics_clinic_api.Attributes;
    using pediatrics_clinic_contracts.Models;
    using pediatrics_clinic_contracts.Models.Request;
    using pediatrics_clinic_contracts.Models.Response;
    using pediatrics_clinic_services.Interfaces;

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(ILogger<AuthController> logger, IUserService userService) : BaseController(logger)
    {
        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequestDto request)
        {
            _logger.LogInformation($"Register attempt for email: ${request.Email}, role: ${request.Role}");
            Result<NewRegisterUserResponse> result = await userService.CreateNewUserAsync(request);
            if (result.IsFailure)
            {
                _logger.LogError($"Registration failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"User Register Successfully: ${result.Data.User.UserName} (${result.Data.User.Role})");
            return Ok(result.Data);
        }

        [HttpPost("login")]
        [HttpPost("verify-user")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto request)
        {
            _logger.LogInformation($"Login attempt for email: ${request.Email}");
            Result<NewRegisterUserResponse> result = await userService.LoginUserAsync(request);
            if (result.IsFailure)
            {
                _logger.LogError($"Login failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"User logged in successfully: ${result.Data.User.UserName} (${result.Data.User.Role})");
            return Ok(result.Data);
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfileAsync([FromQuery] GetProfileRequestDto request)
        {
            object userIdObj = null;
            if (HttpContext.Items.TryGetValue("User", out userIdObj))
            { }
            var userId = request.userId;
            if (userId == null && userIdObj != null)
            {
                // Try to cast to dynamic to access Id property
                try
                {
                    userId = (userIdObj as dynamic).Id;
                }
                catch
                {
                    _logger.LogError("Unable to retrieve user Id from HttpContext.Items[\"User\"]");
                    return StatusCode(500, new BaseReponse { Message = "Unable to retrieve user Id." });
                }
            }
            _logger.LogInformation($"Get profile for user id: ${userId}");
            Result<UserProfile> result = await userService.GetUserProfileById(userId);
            if (result.IsFailure)
            {
                _logger.LogError($"Get Profile failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"User profile fetched successfully: ${result.Data.UserName} (${result.Data.Role})");
            return Ok(result.Data);
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfileAsync([FromBody] UserUpdateRequestDto request)
        {
            _logger.LogInformation($"Update profile for email id: ${request.Email}");
            Result<UserProfile> result = await userService.UpdateUserProfileAsync(request);
            if (result.IsFailure)
            {
                _logger.LogError($"Update failed: {result.ErrorMessage}");
                return StatusCode((int)result.StatusCode, new BaseReponse { Message = result.ErrorMessage });
            }
            _logger.LogInformation($"User profile update successfully: ${result.Data.UserName} (${result.Data.Role})");
            return Ok(result.Data);
        }
    }
}